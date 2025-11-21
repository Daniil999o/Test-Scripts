using System.Linq;
using UnityEngine;
using DictionaryExtension;
using System.Collections.Generic;

public class RadarSetter : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<SpriteType, Sprite> sprites;
    
    [Space]
    
    [SerializeField] private LayerMask layers;
    [SerializeField] private float overlapRadius = 5f;
    [SerializeField] private RadarMark markPrefab;

    [Space]

    [SerializeField] private AudioClip radarSetClip;

    private bool _isMobile;
    
    private enum SpriteType
    {
        None,
        Mine,
        Drone,
        Kamikaze,
        Tank,
        Car,
        Radar,
        Artillery,
        Enemy,
        Building
    }

    private void Start() {
        _isMobile = YG_Provider.IsMobile;
    }
    
    private void Update() {
        if (YG_GameMenu.Paused) return;
        
        if (Input.GetKeyDown(KeyCode.F) && !_isMobile)
            ThrowRaycastAndSetMark();
    }
    
    public void ThrowRaycastAndSetMark() {
        Ray ray = new Ray(transform.position, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 100000f, layers))
            SetMark(GetHitPos(hit, out SpriteType spriteType), spriteType);
    }

    private Transform GetHitPos(RaycastHit hit, out SpriteType spriteType) {
        Collider[] colls = Physics.OverlapSphere(hit.point, overlapRadius, layers);

        List<(SpriteType spriteType, Transform transform, float distance)> foundObjects =
            new List<(SpriteType, Transform, float)>();

        foreach (Collider x in colls) {
            float dist = Vector3.Distance(x.transform.position, hit.point);

            if (x.TryGetComponentInParent(out Mine mine)) {
                foundObjects.Add((SpriteType.Mine, mine.transform, dist));
                continue;
            }
            
            if (x.TryGetComponentInParent(out QuadCopter quad)) {
                foundObjects.Add((SpriteType.Drone, quad.transform, dist));
                continue;
            }
            
            if (x.TryGetComponentInParent(out QuadCopterKamikaze kamikaze)) {
                foundObjects.Add((SpriteType.Kamikaze, kamikaze.transform, dist));
                continue;
            }

            if (x.TryGetComponentInParent(out VehicleType vehicleType)) {
                SpriteType type = vehicleType.isTank ? SpriteType.Tank : SpriteType.Car;
                foundObjects.Add((type, vehicleType.transform, dist));
                continue;
            }

            if (x.TryGetComponentInParent(out Radar radar)) {
                foundObjects.Add((SpriteType.Radar, radar.transform, dist));
                continue;
            }

            if (x.TryGetComponentInParent(out Artillery artillery)) {
                foundObjects.Add((SpriteType.Artillery, artillery.transform, dist));
                continue;
            }

            if (x.TryGetComponentInParent(out Health health) && health.healthType == HealthType.Enemy) {
                foundObjects.Add((SpriteType.Enemy, health.transform, dist));
                continue;
            }

            if (x.TryGetComponentInParent(out FracturedObject fracturedObject)) {
                foundObjects.Add((SpriteType.Building, fracturedObject.transform, dist));
                continue;
            }
        }

        SpriteType[] priorityOrder = {
            SpriteType.Mine, SpriteType.Drone, SpriteType.Kamikaze, SpriteType.Tank, SpriteType.Car, SpriteType.Radar,
            SpriteType.Artillery, SpriteType.Enemy, SpriteType.Building
        };

        foreach (SpriteType type in priorityOrder) {
            List<(SpriteType spriteType, Transform transform, float distance)> candidates =
                foundObjects.Where(obj => obj.spriteType == type).OrderBy(obj => obj.distance).ToList();
            if (candidates.Count > 0) {
                spriteType = candidates[0].spriteType;
                return candidates[0].transform;
            }
        }

        spriteType = SpriteType.None;
        Transform t = new GameObject("Mark").transform;
        t.position = hit.point;
        return t;
    }

    private void SetMark(Transform t, SpriteType spriteType) {
        Color c;

        switch (spriteType) {
            case SpriteType.Mine:
                c = new Color(200f / 255f, 120f / 255f, 0);
                break;
            case SpriteType.Drone:
                c = new Color(140f / 255f, 10f / 255f, 220f / 255f);
                break;
            case SpriteType.Kamikaze:
                c = new Color(254f / 255f, 200f / 255f, 50f / 255f);
                break;
            case SpriteType.Tank:
                c = new Color(15f / 255f, 15f / 255f, 15f / 255f);
                break;
            case SpriteType.Car:
                c = new Color(174f / 255f, 174f / 255f, 174f / 255f);
                break;
            case SpriteType.Radar:
                c = new Color(60f / 255f, 120f / 255f, 250f / 255f);
                break;
            case SpriteType.Artillery:
                c = new Color(126f / 255f, 0, 0);
                break;
            case SpriteType.Enemy:
                c = new Color(234f / 255f, 0, 0);
                break;
            case SpriteType.Building:
                c = new Color(155f / 255f, 233f / 255f, 0);
                break;
            case SpriteType.None:
                c = Color.white;
                break;
            
            default:
                c = Color.white;
                break;
        }
        
        RadarMark mark = Instantiate(markPrefab, t.position, Quaternion.identity);
        mark.transform.localScale = 0.4f.OneVector3();
        mark.transform.SetParent(t);
        mark.SetSprite(sprites.GetKey(spriteType), c);
        
        radarSetClip.PlayFx();
    }
}