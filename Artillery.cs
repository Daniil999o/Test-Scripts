using UnityEngine;

public class Artillery : FollowingEnemy
{
    [Header("General")]
    public bool dieYourSelf = true;
    [SerializeField] private bool alive = true;
    [SerializeField] private bool active;
    [SerializeField] private bool canShoot = true;

    [Space]
    [Header("Shooting")]
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform[] shootPoints;

    [SerializeField] private Rigidbody tankBullet;
    [SerializeField] private float distanceForceModifier = 3.03f;
    [SerializeField] private float elevationAngleModifier = 7.92f;
    [SerializeField] private float shootingMaxDistance = 400f;
    [SerializeField] private float shootDelay = 3f;
    [SerializeField] private float predictionModifier = 0.5f;

    [Space]
    [Header("Effects")]
    [SerializeField] private ParticleSystem shootParticle;
    [SerializeField] private ParticleSystem[] shootParticles;

    [SerializeField] private AudioSource shootSource;
    [SerializeField] private AudioClip[] shootClips;

    [Space]
    
    [Header("Tower and Gun")]
    [SerializeField] private float turretAimModificator = 1f;
    [SerializeField] private bool useLookAt;
    [SerializeField] private float lookAtUpValue;
    [SerializeField] private bool bulletDelay = true;
    [SerializeField] private float towerSpeed = 2f;
    [SerializeField] private Vector3 randomOffset = Vector3.zero;

    [SerializeField] private bool useZUp;
    [SerializeField] private bool isHand;
    [SerializeField] private Transform tower;
    [SerializeField] private float gunSpeed = 4f;
    [SerializeField] private Transform gun;

    [Space]

    [Header("Clamp Rotation")]
    [SerializeField] private bool clampRotation;
    [SerializeField] private Vector3 minTower;
    [SerializeField] private Vector3 maxTower;
    [SerializeField] private Vector3 minGun;
    [SerializeField] private Vector3 maxGun;
    
    [Space]
    
    [Header("Fractures")]
    [SerializeField] private FracturedObject[] fractures;
    [SerializeField] private Health[] healths;
    [SerializeField] private Rigidbody[] details;

    private bool FracturedEnabled {
        set {
            // foreach (var x in fractures) x.enabled = value;
            foreach (var x in details) x.isKinematic = !value;
            
            if (!value) return;
            
            foreach (var x in healths) x.ApplyDamage(100000);
        }
    }

    public void Die() {
        if (!alive) return;
        
        alive = false;

        FracturedEnabled = true;
    }

    private Transform _transform;
    private Rigidbody _player;

    private float _distance;

    private float _shootTimer;

    private Vector3 _predictedPosition;

    private int _shootPointId;
    private float _hitChecking;

    private void Awake() {
        _transform = GetComponent<Transform>();
    }

    private void Start() {
        FracturedEnabled = false;
    }

    private void Update() {
        if (!alive) return;

        if (_shootTimer > 0f) _shootTimer -= Time.deltaTime;
        if (_hitChecking > 0f) _hitChecking -= Time.deltaTime;

        if (!active) return;

        if (!_player) _player = FindFirstObjectByType<RTC_TankController>(FindObjectsInactive.Include).Rigid;

        _distance = Vector3.Distance(_player.position, _transform.position);
        if (predictionModifier > 0f) {
            float predictModifier = _distance / predictionModifier;
            
            _predictedPosition = _player.position + _player.velocity * predictModifier * Random.Range(0.9f, 1.1f) * 0.01f;
        } else {
            _predictedPosition = _player.position;
        }
        
        if (_distance > shootingMaxDistance) return;
        
        TowerLogic();
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawCube(_predictedPosition, VectorsExtensions.OneVector3(3f));
    }

    private void TowerLogic() {
        Vector3 pos = _predictedPosition;

        if (useLookAt) pos += randomOffset.Randomize();
        
        Vector3 towerDirection = pos - tower.position;
        Quaternion towerRotation;

        Vector3 upwards = useZUp ? Vector3.forward : Vector3.up;
        Vector3 upwardsInvert = useZUp ? Vector3.up : Vector3.forward;

        if (isHand) {
            towerRotation = Quaternion.FromToRotation(upwardsInvert, towerDirection);
        } else {
            towerDirection.y = 0f;
            towerRotation = Quaternion.LookRotation(towerDirection, upwards);
        }

        tower.rotation = Quaternion.Slerp(tower.rotation, towerRotation, towerSpeed * Time.deltaTime);

        Vector3 angles;
        
        if (!isHand) {
            angles = tower.localEulerAngles;
            angles.x = angles.z = 0f;
            tower.localRotation = Quaternion.Euler(angles);
        }
        
        Vector3 gunDirection = pos - gun.position;

        Quaternion gunRotation;
        
        if (isHand)
            gunRotation = Quaternion.FromToRotation(upwardsInvert, gunDirection);
        else
            gunRotation = Quaternion.LookRotation(gunDirection, upwards);

        if (!useLookAt) {
            float elevationAngle = _distance / elevationAngleModifier;
            gunRotation *= Quaternion.Euler(-elevationAngle, 0f, 0f);
        }

        gun.rotation = Quaternion.Slerp(gun.rotation, gunRotation, gunSpeed * Time.deltaTime);

        if (useLookAt && !isHand) {
            angles = gun.localEulerAngles;
            angles.z = angles.y = 0f;
            angles.x += lookAtUpValue;
            
            gun.localRotation = Quaternion.Euler(angles);
        }


        if (clampRotation) {
            tower.localRotation = LimitRotation(tower.localRotation, minTower, maxTower);
            gun.localRotation = LimitRotation(gun.localRotation, minGun, maxGun);
        }
        
        if (_shootTimer > 0f) return;
        
        if (useLookAt) {
            if (_hitChecking > 0f) return;

            _hitChecking = 0.2f;
            
            Transform point = shootPoint;

            if (shootPoints.Length > 0) {
                point = shootPoints[_shootPointId];
            }
            
            Ray ray = new Ray(point.position, point.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, shootingMaxDistance)) {
                if (hit.transform.GetComponentInParent<Tank>()) {
                    Shoot();
                    return;
                }
            }
        }
        
        if (Quaternion.Angle(gun.rotation, gunRotation) < turretAimModificator)
            Shoot();
    }

    private Quaternion LimitRotation(Quaternion targetRotation, Vector3 minRot, Vector3 maxRot) {
        Vector3 euler = targetRotation.eulerAngles;

        euler.x = Mathf.Clamp(Mathf.DeltaAngle(0, euler.x), minRot.x, maxRot.x);
        euler.y = Mathf.Clamp(Mathf.DeltaAngle(0, euler.y), minRot.y, maxRot.y);
        euler.z = Mathf.Clamp(Mathf.DeltaAngle(0, euler.z), minRot.z, maxRot.z);
        
        return Quaternion.Euler(euler);
    }

    private void Shoot() {
        if (!canShoot) return;
        
        if (_shootTimer > 0f) return;

        if (bulletDelay) {
            _shootTimer = shootDelay + Random.Range(0f, 2f);

            Invoke(nameof(BulletShoot), Random.Range(0.0f, 0.1f));
        } else {
            _shootTimer = shootDelay * Random.Range(0.9f, 1.1f);
            BulletShoot();
        }
    }

    private void BulletShoot()
    {
        shootSource.PlayOneShot(shootClips.Choice());

        Transform point = shootPoint;
        ParticleSystem particle = shootParticle;

        if (shootPoints.Length > 0) {
            point = shootPoints[_shootPointId];
            particle = shootParticles[_shootPointId];

            if (_shootPointId >= shootPoints.Length) _shootPointId = 0;
        }
        
        particle.Play();
        
        Rigidbody bullet = Instantiate(tankBullet, point.position, point.rotation);

        float predictedForce = _distance * distanceForceModifier * Random.Range(0.95f, 1.05f);
        
        if (bullet.TryGetComponent(out RTC_Projectile projectile))
            projectile.AddIgnoredArtillery(this);

        predictedForce = Mathf.Clamp(predictedForce, 500f, 100000f);
        
        // print($"Force: {predictedForce}");
        
        bullet.AddForce(point.forward * predictedForce, ForceMode.Impulse);
    }

    public override void StartFollowing() {
        EnemiesVoices.Instance.PlayArtillery();
        Invoke(nameof(EnableActive), Random.Range(3f, 6f));
    }

    public override void StartFollowingSilent(float timer) {
        Invoke(nameof(EnableActive), timer);
    }

    private void EnableActive() {
        active = true;
    }

    public void ActiveSet(bool value) => active = value;
}