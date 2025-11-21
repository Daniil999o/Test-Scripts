using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

public class SlowMotionCamera : MonoBehaviour
{
    [SerializeField] private float slowMotionTimeScale = 0.2f;
    [SerializeField] private float startFollowSpeed = 5f;
    [SerializeField] private float explosionViewDuration = 1f;
    [SerializeField] private AnimationCurve slowMotionCurve = AnimationCurve.EaseInOut(0, 0.2f, 1, 1f);
    [SerializeField] private AnimationCurve slowMotionSpeedCurve = AnimationCurve.EaseInOut(0, 0.2f, 1, 1f);
    [SerializeField] private float maxOffset = 5f;
    [SerializeField] private float cameraShakeMagnitude = 0.5f;
    [SerializeField] private float cameraShakeDuration = 0.2f;

    [Space]

    [SerializeField] private GameObject skipWindow;
    
    [Space]

    [SerializeField] private LayerMask healthLayers;

    [Space]

    [SerializeField] private AudioSource slowMotionSource;
    [SerializeField] private AudioClip inClip;
    [SerializeField] private AudioClip outClip;

    private Transform _projectile;
    private RTC_Projectile _projectileRtc;
    
    private Vector3 _offset;
    private float _defaultTimeScale;
    private Vector3? _explosionPos;
    private Transform _transform;
    private bool _isShaking;

    private float _followSpeed;

    private float _followTime;

    private Health[] _healths;
    private Health _currentHealth;

    private float _healthsSelectTimer;

    private Camera _cam;

    private float Fov {
        get => _cam.fieldOfView;
        set => _cam.fieldOfView = value;
    }


    private void Awake() {
        _cam = GetComponent<Camera>();
        
        _healths = FindObjectsByType<Health>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        _transform = GetComponent<Transform>();
        _defaultTimeScale = Time.timeScale;
        
        skipWindow.SetActive(false);
    }

    public void StartFollowingProjectile(RTC_Projectile projectileToFollow) {
        CancelInvoke(nameof(ResetCamera));
        CancelInvoke(nameof(PlaySlowMotionOut));
        StopAllCoroutines();
        
        _isShaking = false;
        
        slowMotionSource.PlayOneShot(inClip);
        
        _transform = GetComponent<Transform>();
        
        if (!projectileToFollow) {
            ResetCamera();
            return;
        }

        _followTime = 0f;

        Fov = 50f;

        _currentHealth = null;
        
        _defaultTimeScale = 1f;
        _projectileRtc = projectileToFollow;
        _projectile = projectileToFollow.transform;
        
        _transform.position = _projectile.position + Vector3.up * 5f;
        _transform.LookAt(_projectile.position);

        _followSpeed = startFollowSpeed;

        _offset = Random.insideUnitSphere * maxOffset; 
        _offset.z = Mathf.Abs(_offset.z);

        skipWindow.SetActive(true);
        
        StartCoroutine(SlowMotionCoroutine());
    }

    private IEnumerator SlowMotionCoroutine() {
        float elapsedTime = 0f;
        
        while (_projectile != null) {
            elapsedTime += Time.deltaTime;
            Time.timeScale = slowMotionCurve.Evaluate(elapsedTime);
            
            yield return null;
        }
    }

    private void Update() {
        if (YG_GameMenu.Paused) return;
        
        if (Input.GetKeyDown(KeyCode.Space) && enabled && skipWindow.activeSelf)
            SkipFollowing();
        
        _followTime += Time.deltaTime;
        
        _followSpeed = startFollowSpeed * _projectileRtc.speedModifier * slowMotionSpeedCurve.Evaluate(_followTime);

        if (!_projectile) return;

        if (_healthsSelectTimer <= 0f) {
            SelectHealths();
            _healthsSelectTimer = 0.1f;
        } else {
            _healthsSelectTimer -= Time.deltaTime;
        }
    }

    // private void SelectHealths() {
    //     if (_currentHealth) return;
    //     
    //     List<Health> myHealths = new List<Health>();
    //     
    //     for (int i = 0; i < _healths.Length; i++) {
    //         Health cur = _healths[i];
    //         if (cur && !cur.Died && Vector3.Distance(_projectile.position, cur.hips.position) < 60f) {
    //             myHealths.Add(cur);
    //         }
    //     }
    //
    //     if (myHealths.Count > 0) {
    //         myHealths = myHealths.OrderBy(x => Vector3.Distance(_projectile.position, x.hips.position)).ToList();
    //         _currentHealth = myHealths.First();
    //     }
    // }
    
    private void SelectHealths() {
        if (_currentHealth || _projectileRtc.isAviabomb) return;

        List<Health> suitableHealths = new List<Health>();
        List<Health> otherHealths = new List<Health>();

        float coneAngle = 40f;
        float maxDistance = 100f;

        RaycastHit[] hits = Physics.SphereCastAll(_projectile.position, maxDistance / 2f, _projectile.transform.forward,
            maxDistance, healthLayers
        );

        foreach (RaycastHit hit in hits) {
            Health health = hit.collider.GetComponentInParent<Health>();
            
            if (health && !health.Died) {
                Vector3 directionToTarget = (hit.collider.transform.position - _projectile.position).normalized;
                float angle = Vector3.Angle(_projectile.transform.forward, directionToTarget);
                
                if (angle <= coneAngle) {
                    suitableHealths.Add(health);
                } else {
                    otherHealths.Add(health);
                }
            }
        }
        
        if (suitableHealths.Count == 0) {
            Collider[] colliders = Physics.OverlapSphere(_projectile.position, maxDistance, healthLayers);
            
            foreach (Collider collider in colliders) {
                Health health = collider.GetComponentInParent<Health>();
                
                if (health && !health.Died && !otherHealths.Contains(health)) {
                    otherHealths.Add(health);
                }
            }
        }

        otherHealths = otherHealths.Where(x => Vector3.Distance(_projectile.position, x.hips.position) < 15f).ToList();
        
        if (suitableHealths.Count > 0) {
            _currentHealth = suitableHealths.OrderBy(x => Vector3.Distance(_projectile.position, x.hips.position)).First();
        } else if (otherHealths.Count > 0) {
            _currentHealth = otherHealths.OrderBy(x => Vector3.Distance(_projectile.position, x.hips.position)).First();
        }
    }

    private void LateUpdate() {
        if (YG_GameMenu.Paused) return;
        
        if (_currentHealth) {
            Transform t = _currentHealth.lookPoint;
            Vector3 pos = t.position;
            
            _transform.position = Vector3.Lerp(_transform.position, pos,
                _followSpeed * 1000f * Time.deltaTime
            );
            
            _transform.LookAt(_projectile ? _projectile.position : _currentHealth.hips.position);
        } else if (_projectile) {
            Vector3 offset = _offset * (_projectileRtc.isAviabomb ? 10f : 1f);

            if (_projectileRtc.isAviabomb) {
                _transform.position = Vector3.Lerp(_transform.position, _projectile.position + _offset * 3f,
                    _followSpeed * Time.deltaTime
                );

                Vector3 pos = _transform.position;
                pos.y = Mathf.Clamp(pos.y, _projectile.position.y + 1f, _projectile.position.y + 5f);
                _transform.position = pos;
            } else {
                _transform.position = Vector3.Lerp(_transform.position, _projectile.position + _offset,
                    _followSpeed * Time.deltaTime
                );

                Vector3 pos = _transform.position;
                pos.y = Mathf.Clamp(pos.y, _projectile.position.y + 1f, _projectile.position.y + 5f);
                _transform.position = pos;
            }
            
            _transform.LookAt(_projectile.position);
        } else if (_explosionPos != null) {
            if (_projectileRtc.isAviabomb) {
                _transform.position = Vector3.Lerp(_transform.position, (Vector3)_explosionPos + _offset * 10f + Vector3.up * 50f,
                    _followSpeed * 5f * Time.deltaTime
                );
            } else {
                _transform.position = Vector3.Lerp(_transform.position, (Vector3)_explosionPos + _offset + Vector3.up * 3f,
                    _followSpeed * 0.01f * Time.deltaTime
                );
            }
            
            _transform.LookAt((Vector3)_explosionPos);
        }
    }

    private IEnumerator ShakeCamera() {
        float elapsed = 0f;
        
        while (enabled && elapsed < cameraShakeDuration) {
            elapsed += Time.unscaledDeltaTime;
            _transform.position += Random.insideUnitSphere * cameraShakeMagnitude;
            yield return null;
        }
    }


    public void StopFollowing(Vector3 pos) {
        if (!enabled) return;
        
        Fov = 60f;
        _projectile = null;
        _explosionPos = pos;
        Time.timeScale = slowMotionTimeScale;
        
        if (!_isShaking) {
            StartCoroutine(ShakeCamera());
            _isShaking = true;
        }
        
        float modifier = Mathf.Clamp(_followTime / 1f, 0.2f, 1f);
        float time = explosionViewDuration * modifier;
        
        Invoke(nameof(ResetCamera), time);
        Invoke(nameof(PlaySlowMotionOut), time * 0.8f);
    }

    public void SkipFollowing() {
        if (!enabled) return;
        
        CancelInvoke(nameof(ResetCamera));
        CancelInvoke(nameof(PlaySlowMotionOut));
        StopAllCoroutines();
        
        skipWindow.SetActive(false);
        
        ResetCamera();
        PlaySlowMotionOut();
    }

    private void PlaySlowMotionOut() {
        slowMotionSource.PlayOneShot(outClip);
    }
    
    private void ResetCamera() {
        skipWindow.SetActive(false);
        slowMotionSource.PlayOneShot(outClip);
        Time.timeScale = 1;
        CameraDisabler.Instance.DisableSlowMotion();
        _explosionPos = null;
        _isShaking = false;
    }
}