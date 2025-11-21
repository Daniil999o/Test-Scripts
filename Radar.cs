using UnityEngine;
using System.Collections;

public class Radar : MonoBehaviour
{
    [SerializeField] private float radarDistance = 10f;
    [SerializeField] private float radarTimer = 3f;

    [Space]

    [SerializeField] private AudioSource source;

    [Space]

    [SerializeField]  private FollowingEnemy[] enemiesToFollow;

    private float _distance;
    private float _myTimer;

    private Transform _player;
    private Transform _transform;
    
    private bool _radarPlayed;

    private bool _destroyed;
    
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radarDistance);
    }

    private void Awake() {
        _transform = GetComponent<Transform>();
        _player = FindFirstObjectByType<Tank>(FindObjectsInactive.Include).transform;
        
        source.minDistance = radarDistance * 0.2f;
        source.maxDistance = radarDistance * 1.1f;
    }

    private void Update() {
        _distance = Vector3.Distance(_player.position, _transform.position);
        
        CheckDistance();
        CheckTimer();
        UpdateAudio();
    }

    private void CheckDistance() {
        if (_distance < radarDistance) {
            if (_radarPlayed) return;
            
            if (_myTimer < radarTimer)
                _myTimer += Time.deltaTime;
            else
                PlayRadar();
        } else {
            if (_myTimer > 0f)
                _myTimer -= 1.5f * Time.deltaTime;
        }
    }

    private void CheckTimer() {
        RadarUI.Instance.SetRadarInfo(this, _myTimer, radarTimer);
    }

    private void UpdateAudio() {
        float pitch = 0.5f + (_radarPlayed ? 1f : _myTimer / radarTimer) * 3f;

        source.pitch = pitch;
        
        if (!source.isPlaying)
            source.Play();
    }

    private void PlayRadar() {
        if (_radarPlayed) return;
        
        _radarPlayed = true;
        _myTimer = 0f;

        StartCoroutine(IE_RadarPlay());
    }

    private IEnumerator IE_RadarPlay() {
        foreach (var x in enemiesToFollow) x.StartFollowing();
        
        yield return new WaitForSeconds(3f);

        // yield return new WaitUntil(() => enabled && _distance > radarDistance);
        //
        // _radarPlayed = false;
        
        Destroy(source);
        Destroy(this);
    }
}