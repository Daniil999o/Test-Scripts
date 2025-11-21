using TMPro;
using UnityEngine;

public class DeformationOptions : MonoBehaviour
{
    private static bool TerrainDeformation {
        get {
            TerrainDeformationCached = PlayerPrefs.GetInt("OPTIONS_TERRAIN_DEFORMATION", 1) == 1;

            return TerrainDeformationCached;
        }
        set {
            PlayerPrefs.SetInt("OPTIONS_TERRAIN_DEFORMATION", value ? 1 : 0);
            TerrainDeformationCached = value;
        }
    }
    
    public static bool TerrainDeformationCached { get; set; }
    
    private static bool Trails {
        get {
            TrailsCached = PlayerPrefs.GetInt("OPTIONS_TRAILS", 1) == 1;

            return TrailsCached;
        }
        set {
            PlayerPrefs.SetInt("OPTIONS_TRAILS", value ? 1 : 0);
            TrailsCached = value;
        }
    }
    
    public static bool TrailsCached { get; set; }

    [SerializeField] private TMP_Text terrainDeformationInfo;
    [SerializeField] private TMP_Text trailsInfo;

    private void Start() {
        terrainDeformationInfo.text = TerrainDeformation ? "ВКЛ" : "ВЫКЛ";
        trailsInfo.text = Trails ? "ВКЛ" : "ВЫКЛ";
    }

    public void ChangeTerrainDeformation() {
        TerrainDeformation = !TerrainDeformation;
        terrainDeformationInfo.text = TerrainDeformation ? "ВКЛ" : "ВЫКЛ";
    }
    
    public void ChangeTrails() {
        Trails = !Trails;
        trailsInfo.text = Trails ? "ВКЛ" : "ВЫКЛ";
    }
}