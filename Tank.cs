using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(RTC_TankController), typeof(RTC_TankGunController))]
public class Tank : MonoBehaviour
{
    [SerializeField] private Health health;

    [Space]

    [SerializeField] private GameObject fire;
    [SerializeField] private BoxCollider hingeCollider;
    [SerializeField] private BoxCollider tankCollider;
    [SerializeField] private HingeJoint hingeJoint;
    [SerializeField] private Rigidbody hingeRigidbody;
    [SerializeField] private GameObject destroyEffect;

    [Space]

    [Header("UI")]
    [SerializeField] private Image tankBodyImage;
    [SerializeField] private Image tankGunImage;

    [Space]

    [Header("Sprites")]
    [SerializeField] private Color baseColor = Color.white;
    [SerializeField] private Color dieColor = Color.red;
    [SerializeField] private Sprite[] tankBodySprites;
    [SerializeField] private Sprite[] tankGunSprites;

    [Space]

    [Header("Material Changer")]
    [SerializeField] private YG_MaterialChanger[] bodyMaterials;
    [SerializeField] private YG_MaterialChanger[] gunMaterials;

    [Space]

    [Header("Audio")]
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private AudioClip[] lowDamageClips;
    [SerializeField] private AudioClip[] hardDamageClips;
    [SerializeField] private AudioClip[] tankClips;
    
    public bool Died => health.Died;

    public void ApplyDamage(float damage) {
        health.ApplyDamage(damage);
    }
    
    private RTC_TankController _controller;
    private RTC_TankGunController _gun;
    private TankTracks _tracks;

    private bool _reloading;
    private float _timer;

    private bool _died;

    private Vector3 _oldDamagePos;
    
    public void Explosion(Vector3 pos, float force) {
        _controller.Rigid.velocity = Vector3.zero;
        _controller.Rigid.AddForceAtPosition((transform.position - pos) * force, pos, ForceMode.Impulse);
        _oldDamagePos = pos;
    }

    private void Awake() {
        _controller = GetComponent<RTC_TankController>();
        _gun = GetComponent<RTC_TankGunController>();
        _tracks = GetComponent<TankTracks>();

        health.OnHealthUpdate += UpdateHealthInfo;
        health.OnDie += Die;
        health.OnDamage += OnDamage;
        
        fire.SetActive(false);
        destroyEffect.SetActive(false);
        hingeCollider.enabled = false;
    }

    private void UpdateHealthInfo() {
        float healthDifferenceInverse = 1f - health.HealthDifference;
        
        tankBodyImage.color = tankGunImage.color = Color.Lerp(baseColor, dieColor, healthDifferenceInverse);

        int spriteIndex = (int)(healthDifferenceInverse * 3f);

        tankBodyImage.sprite = tankBodySprites[spriteIndex];
        tankGunImage.sprite = tankGunSprites[spriteIndex];

        if (Died) return;
        
        int bodyMatDiff = (int)(healthDifferenceInverse * 3f);
        
        foreach (var x in bodyMaterials)
            x.SetMaterialsIndex(bodyMatDiff);
        
        foreach (var x in gunMaterials)
            x.SetMaterialsIndex(bodyMatDiff);
    }

    private void OnDamage(float damage) {
        if (Died) return;
        
        bool hard = damage >= 250f;

        PlayVoice(hard ? hardDamageClips : lowDamageClips);
    }

    private void PlayVoice(AudioClip[] clips) {
        voiceSource.Stop();
        voiceSource.clip = clips.Choice();
        voiceSource.Play();
    }

    private void Die() {
        StartCoroutine(IE_Die());
    }

    private IEnumerator IE_Die() {
        if (_died) yield break;

        _died = true;
        
        fire.SetActive(true);

        _controller.steerInput = 0f;
        _controller.brakeInput = 0f;
        _controller.gasInput = 0f;

        _controller.canControl = false;

        yield return null;
        
        _controller.enabled = false;
        _gun.enabled = false;
        _tracks.drawTracks = false;

        FindFirstObjectByType<AviationForce>(FindObjectsInactive.Include).enabled = false;
        FindFirstObjectByType<Optics>(FindObjectsInactive.Include).enabled = false;
        
        PlayVoice(tankClips);

        yield return new WaitForSeconds(Random.Range(2f, 4f));

        foreach (var x in GetComponentsInChildren<AudioSource>()) {
            if (x.gameObject != gameObject && x.gameObject != destroyEffect && x.gameObject != fire)
                Destroy(x.gameObject);
        }

        Destroy(tankCollider);
        
        destroyEffect.SetActive(true);
        
        Destroy(hingeJoint);

        yield return null;
        
        hingeRigidbody.transform.SetParent(null);

        yield return null;
        
        hingeRigidbody.isKinematic = true;

        hingeRigidbody.mass = 1000f;
        
        hingeRigidbody.Sleep();
        hingeRigidbody.isKinematic = false;
        hingeRigidbody.Sleep();
        hingeCollider.enabled = true;
        
        // hingeRigidbody.AddForce(Vector3.up * 20000f, ForceMode.Impulse);

        hingeRigidbody.AddForceAtPosition((hingeRigidbody.transform.position - transform.position) * 15000f,
            transform.position,
            ForceMode.Impulse
        );
        
        foreach (var x in bodyMaterials)
            x.SetMaterialsIndex(4);
        
        foreach (var x in gunMaterials)
            x.SetMaterialsIndex(4);

        yield return new WaitForSeconds(3f);
        
        FindFirstObjectByType<GameInfo>().Die();
    }

    private void Update() {
        // if (!_reloading && _gun.reloading) {
        //     _reloading = true;
        //     VoiceController.Instance.PlayReload();
        // } else if (_reloading && !_gun.reloading) {
        //     _reloading = false;
        // }

        if (_timer > 0f) _timer -= Time.deltaTime;
        
        #if UNITY_EDITOR
        
        if (Input.GetKeyDown(KeyCode.O)) health.ApplyDamage(100f);
        if (Input.GetKeyDown(KeyCode.P)) health.ApplyDamage(-100f);
        
        #endif
    }

    private void OnCollisionEnter(Collision other) {
        if (_timer > 0f || Died) return;

        if (other.gameObject.TryGetComponentInParent(out FracturedObject obj)) {
            obj.NotifyImpact(other.GetContact(0).point);
            _timer = 1f;
        } else if (other.gameObject.TryGetComponentInParent(out Health health) && !health.Died) {
            health.ApplyDamage(1000f);
        }
    }
}