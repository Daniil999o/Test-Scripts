using UnityEngine;

public class CensorController : MonoBehaviour
{
    public Material censorMaterial;

    [Range(10.0f, 100.0f)]
    public float pixelSize = 30.0f;
    
    [Tooltip("Noise Strength")]
    [Range(0.0f, 0.5f)]
    public float noiseStrength = 0.1f;
    
    [Tooltip("Noise Flickering Speed")]
    [Range(0.1f, 10.0f)]
    public float flickerSpeed = 2.0f;

    public Vector2 uvStart = new Vector2(0.25f, 0.25f);
    public Vector2 uvSize = new Vector2(0.5f, 0.5f);
    
    private static readonly int PixelSizeID = Shader.PropertyToID("_PixelSize");
    private static readonly int NoiseStrengthID = Shader.PropertyToID("_NoiseStrength");
    private static readonly int FlickerSpeedID = Shader.PropertyToID("_FlickerSpeed");
    private static readonly int CensorUVStartID = Shader.PropertyToID("_CensorUVStart");
    private static readonly int CensorUVSizeID = Shader.PropertyToID("_CensorUVSize");


    private void Start() {
        if (!censorMaterial) {
            Debug.LogError("Censor Material not assigned in CensorController.");
            enabled = false;
            return;
        }
        
        if (!censorMaterial.name.Contains("(Instance)")) {
             censorMaterial = new Material(censorMaterial);
        }
        
        UpdateShaderProperties();
    }

    private void Update() {
        UpdateShaderProperties();
    }

    private void UpdateShaderProperties() {
        censorMaterial.SetFloat(PixelSizeID, pixelSize);
        censorMaterial.SetFloat(NoiseStrengthID, noiseStrength);
        censorMaterial.SetFloat(FlickerSpeedID, flickerSpeed); // <-- ОБНОВЛЕНИЕ
        censorMaterial.SetVector(CensorUVStartID, new Vector4(uvStart.x, uvStart.y, 0, 0));
        censorMaterial.SetVector(CensorUVSizeID, new Vector4(uvSize.x, uvSize.y, 0, 0));
    }

    public void SetCensorArea(float x, float y, float w, float h) {
        uvStart.x = Mathf.Clamp01(x);
        uvStart.y = Mathf.Clamp01(y);
        uvSize.x = Mathf.Clamp01(w);
        uvSize.y = Mathf.Clamp01(h);
    }
}