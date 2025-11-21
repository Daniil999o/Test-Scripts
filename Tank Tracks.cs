using UnityEngine;

public class TankTracks : MonoBehaviour
{
    [Header("Track")]
    [SerializeField] private float trackWidth = 1f;
    [SerializeField] private float trackLength = 2f;
    [SerializeField] private float trackFrontOffset = 0.2f;

    [Header("Terrain Layers")]
    [SerializeField] private int textureLayer;
    [SerializeField] private int craterTextureLayer;

    [Header("Deformation")]
    [SerializeField] private float groundPressure = 10f;
    [SerializeField] private float maxDeformation = 0.5f;
    [SerializeField] private float updateInterval = 0.2f;

    private Terrain _terrain;
    private RTC_TankController _tankController;

    private RenderTexture _trackMask;
    private TerrainData _terrainData;
    private float[,,] _alphaMapBackup;

    private float[,] _originalHeights;
    private float _deformationModifier;

    private float _nextUpdateTime;
    private Texture2D _tempTexture;
    
    private float _heightmapToTerrainX;
    private float _heightmapToTerrainZ;
    private float _alphamapToTerrainX;
    private float _alphamapToTerrainZ;

    private Transform _transform;

    [HideInInspector] public bool drawTracks = true;

    [HideInInspector] public bool activeTracks = true;

    private static TankTracks _instance;

    public static TankTracks Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<TankTracks>(FindObjectsInactive.Include);

            return _instance;
        }
    }

    private void Awake() {
        drawTracks = true;
        activeTracks = true;
        
        
        _transform = GetComponent<Transform>();
        
        _tankController = GetComponent<RTC_TankController>();
        _terrain = Terrain.activeTerrain;
        _terrainData = _terrain.terrainData;
        
        _heightmapToTerrainX = _terrainData.heightmapResolution / _terrainData.size.x;
        _heightmapToTerrainZ = _terrainData.heightmapResolution / _terrainData.size.z;
        _alphamapToTerrainX = _terrainData.alphamapWidth / _terrainData.size.x;
        _alphamapToTerrainZ = _terrainData.alphamapHeight / _terrainData.size.z;

        _alphaMapBackup = _terrainData.GetAlphamaps(0, 0, _terrainData.alphamapWidth, _terrainData.alphamapHeight);
        _originalHeights = _terrain.terrainData.GetHeights(0, 0, _terrain.terrainData.heightmapResolution,
            _terrain.terrainData.heightmapResolution);

        if (!_trackMask)
            _trackMask = new RenderTexture(_terrainData.alphamapWidth, _terrainData.alphamapHeight, 0,
                RenderTextureFormat.R8);
        
        _tempTexture = new Texture2D(1, 1, TextureFormat.R8, false);
    }

    private void Update() {
        if (!DeformationOptions.TrailsCached) return;
        
        if (!drawTracks || !activeTracks || YG_GameMenu.Paused) return;
        
        if (_tankController && _terrain && _tankController.speed > 5f && Time.time >= _nextUpdateTime) {
            _deformationModifier = _tankController.speed / 60f;
            LeaveTracks();
            _nextUpdateTime = Time.time + updateInterval;
        }
    }
    
    
    private void OnDisable() {
        if (_terrainData != null) {
            _terrainData.SetAlphamaps(0, 0, _alphaMapBackup);
            _terrainData.SetHeights(0, 0, _originalHeights);
        }

        if (_tempTexture != null) {
            Destroy(_tempTexture);
        }
    }

    private void OnDestroy() {
        if (_trackMask != null) {
            _trackMask.Release();
        }
    }

    private void LeaveTracks() {
        Vector3 pos = _transform.position;
        Vector3 right = _transform.right;
        Vector3 front = _transform.forward;
        
        Vector3 leftTrackPos = pos - right * trackWidth / 2f + front * trackFrontOffset;
        Vector3 rightTrackPos = pos + right * trackWidth / 2f + front * trackFrontOffset;
        
        DeformTerrain(leftTrackPos, rightTrackPos);
        PaintTerrain(leftTrackPos, rightTrackPos);
        
        StickToTerrain.UpdateStickObjects();
    }

    private void DeformTerrain(Vector3 leftTrackPos, Vector3 rightTrackPos) {
        ProcessTrackDeformation(leftTrackPos);
        ProcessTrackDeformation(rightTrackPos);
    }

    private void ProcessTrackDeformation(Vector3 trackPos) {
        int terrainX = Mathf.FloorToInt((trackPos.x - _terrain.transform.position.x) * _heightmapToTerrainX);
        int terrainZ = Mathf.FloorToInt((trackPos.z - _terrain.transform.position.z) * _heightmapToTerrainZ);
        
        terrainX = Mathf.Clamp(terrainX, 0, _terrainData.heightmapResolution - 1);
        terrainZ = Mathf.Clamp(terrainZ, 0, _terrainData.heightmapResolution - 1);

        int deformationSize = Mathf.FloorToInt(trackLength * _heightmapToTerrainX);
        deformationSize = Mathf.Min(deformationSize, 8);
        
        if (terrainX + deformationSize >= _terrainData.heightmapResolution)
            deformationSize = _terrainData.heightmapResolution - terrainX - 1;

        if (terrainZ + deformationSize >= _terrainData.heightmapResolution)
            deformationSize = _terrainData.heightmapResolution - terrainZ - 1;

        if (deformationSize <= 0) return;

        float[,] heights = _terrainData.GetHeights(terrainX, terrainZ, deformationSize, deformationSize);
        bool modified = false;

        float deformAmount = groundPressure * _deformationModifier * updateInterval;
        float minNormalizedHeight = ((_terrain.transform.position.y - maxDeformation) - _terrain.transform.position.y) / _terrainData.size.y;

        for (int i = 0; i < deformationSize; i++) {
            for (int j = 0; j < deformationSize; j++) {
                float newHeight = heights[i, j] - deformAmount / _terrainData.size.y;
                if (newHeight < heights[i, j]) {
                    heights[i, j] = Mathf.Max(newHeight, minNormalizedHeight);
                    modified = true;
                }
            }
        }
        
        if (modified) {
            _terrainData.SetHeights(terrainX, terrainZ, heights);
        }
    }

    private void PaintTerrain(Vector3 leftTrackPos, Vector3 rightTrackPos) {
        ProcessTrackTexture(leftTrackPos);
        ProcessTrackTexture(rightTrackPos);
    }

    private void ProcessTrackTexture(Vector3 trackPos) {
        int mapX = Mathf.FloorToInt((trackPos.x - _terrain.transform.position.x) * _alphamapToTerrainX);
        int mapZ = Mathf.FloorToInt((trackPos.z - _terrain.transform.position.z) * _alphamapToTerrainZ);
        
        mapX = Mathf.Clamp(mapX, 0, _terrainData.alphamapWidth - 1);
        mapZ = Mathf.Clamp(mapZ, 0, _terrainData.alphamapHeight - 1);
        
        int textureSize = 2;

        if (mapX + textureSize >= _terrainData.alphamapWidth)
            textureSize = _terrainData.alphamapWidth - mapX;

        if (mapZ + textureSize >= _terrainData.alphamapHeight)
            textureSize = _terrainData.alphamapHeight - mapZ;

        if (textureSize <= 0) return;

        float[,,] alphaMaps = _terrainData.GetAlphamaps(mapX, mapZ, textureSize, textureSize);
        float alphaIncrement = _deformationModifier * updateInterval;

        for (int x = 0; x < textureSize; x++) {
            for (int z = 0; z < textureSize; z++) {
                alphaMaps[x, z, textureLayer] = 1f;
                
                float sum = 0;
                for (int l = 0; l < alphaMaps.GetLength(2); l++) {
                    sum += alphaMaps[x, z, l];
                }

                if (sum > 1f) {
                    float normalizer = 1f / sum;
                    for (int l = 0; l < alphaMaps.GetLength(2); l++) {
                        alphaMaps[x, z, l] *= normalizer;
                    }
                }
            }
        }

        _terrainData.SetAlphamaps(mapX, mapZ, alphaMaps);
    }

    public void CreateExplosionCrater(Vector3 explosionPosition, float radius, float force) {
        ExplosionCheckOut.CheckOut(explosionPosition);
        
        if (!DeformationOptions.TerrainDeformationCached) return;
        
        if (_terrain == null || _terrainData == null) return;

        force *= 0.0001f;

        force *= 1.2f;
        radius *= 1.2f;
        
        force *= Random.Range(0.9f, 2f);
        radius *= Random.Range(0.9f, 2f);
        
        if (explosionPosition.y > _terrain.SampleHeight(explosionPosition) + _terrain.transform.position.y + radius) {
            return;
        }

        DeformTerrainCrater(explosionPosition, radius, force);
        PaintExplosionTexture(explosionPosition, radius);
        
        StickToTerrain.UpdateStickObjects();
    }
    
    private void DeformTerrainCrater(Vector3 explosionPosition, float radius, float force) {
        float relativeX = explosionPosition.x - _terrain.transform.position.x;
        float relativeZ = explosionPosition.z - _terrain.transform.position.z;
        
        int heightmapX = Mathf.FloorToInt(relativeX * _heightmapToTerrainX);
        int heightmapZ = Mathf.FloorToInt(relativeZ * _heightmapToTerrainZ);
        
        int deformationRadius = Mathf.CeilToInt(radius * _heightmapToTerrainX);
        
        int size = deformationRadius * 2 + 1;

        int startX, startZ;
        
        if (heightmapX - deformationRadius < 0 || 
            heightmapZ - deformationRadius < 0 ||
            heightmapX + deformationRadius >= _terrainData.heightmapResolution ||
            heightmapZ + deformationRadius >= _terrainData.heightmapResolution) {
            
            startX = Mathf.Max(0, heightmapX - deformationRadius);
            startZ = Mathf.Max(0, heightmapZ - deformationRadius);
            int endX = Mathf.Min(_terrainData.heightmapResolution - 1, heightmapX + deformationRadius);
            int endZ = Mathf.Min(_terrainData.heightmapResolution - 1, heightmapZ + deformationRadius);

            size = Mathf.Max(endX - startX, endZ - startZ);
            heightmapX = startX + size / 2;
            heightmapZ = startZ + size / 2;
            
            if (size <= 2) return;
        }
        
        startX = Mathf.Max(0, heightmapX - size/2);
        startZ = Mathf.Max(0, heightmapZ - size/2);
        
        if (startX + size >= _terrainData.heightmapResolution)
            size = _terrainData.heightmapResolution - startX - 1;

        if (startZ + size >= _terrainData.heightmapResolution)
            size = _terrainData.heightmapResolution - startZ - 1;

        if (size <= 0) return;

        float[,] heights = _terrainData.GetHeights(startX, startZ, size, size);
        float[,] originalHeights = new float[size, size];
        
        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                originalHeights[z, x] = heights[z, x];
            }
        }
        
        float centerX = heightmapX - startX;
        float centerZ = heightmapZ - startZ;
        
        float maxDepth = force / _terrainData.size.y;
        
        float rimHeight = maxDepth * 0.25f;
        
        float innerRadius = deformationRadius * 0.65f;
        float rimRadius = deformationRadius * 0.85f;
        float outerRadius = deformationRadius * 1.1f;

        float innerRadiusSqr = innerRadius * innerRadius;
        float rimRadiusSqr = rimRadius * rimRadius;
        float outerRadiusSqr = outerRadius * outerRadius;
        
        float ellipseRatio = Random.Range(0.9f, 1.1f);
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float randomOffsetX = Random.Range(-0.1f, 0.1f) * deformationRadius;
        float randomOffsetZ = Random.Range(-0.1f, 0.1f) * deformationRadius;

        bool modified = false;
        
        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                float dx = x - centerX + randomOffsetX;
                float dz = z - centerZ + randomOffsetZ;

                float rotatedX = dx * Mathf.Cos(randomAngle) - dz * Mathf.Sin(randomAngle);
                float rotatedZ = dx * Mathf.Sin(randomAngle) + dz * Mathf.Cos(randomAngle);

                float distSqr = (rotatedX * rotatedX) / (ellipseRatio * ellipseRatio) + (rotatedZ * rotatedZ);

                if (distSqr <= outerRadiusSqr) {
                    float deformation = 0f;

                    if (distSqr <= innerRadiusSqr) {
                        float normalizedDist = Mathf.Sqrt(distSqr) / innerRadius;

                        float depthFactor = Mathf.Pow(normalizedDist, 1.8f);
                        deformation = -maxDepth * (1.0f - depthFactor);

                        deformation *= Random.Range(0.95f, 1.05f);
                    } 
                    else if (distSqr <= rimRadiusSqr) {
                        float t = (Mathf.Sqrt(distSqr) - innerRadius) / (rimRadius - innerRadius);

                        float rimProfile = Mathf.Sin(t * Mathf.PI * 0.5f);
                        deformation = rimHeight * rimProfile;

                        deformation *= Random.Range(0.9f, 1.1f);

                        if (heights[z, x] < originalHeights[z, x] - maxDepth * 0.3f) {
                            deformation *= 0.3f;
                        }
                    }
                    else {
                        float t = (Mathf.Sqrt(distSqr) - rimRadius) / (outerRadius - rimRadius);

                        float falloffProfile = Mathf.Cos(t * Mathf.PI * 0.5f);
                        deformation = rimHeight * 0.6f * falloffProfile;

                        deformation *= Random.Range(0.8f, 1.2f);

                        if (heights[z, x] < originalHeights[z, x] - maxDepth * 0.2f) {
                            deformation *= 0.2f;
                        }
                    }

                    if (deformation < 0) {
                        heights[z, x] = Mathf.Max(heights[z, x] + deformation, 0);
                        modified = true;
                    } else if (deformation > 0) {
                        heights[z, x] += deformation;
                        modified = true;
                    }
                }
            }
        }

        if (modified) {
            ApplySmoothingToHeights(heights, centerX, centerZ, outerRadius, 0.25f);
            SmoothRimEntrance(heights, centerX, centerZ, rimRadius, outerRadius, 0.4f);
            _terrainData.SetHeights(startX, startZ, heights);
        }
    }
    
    private void SmoothRimEntrance(float[,] heights, float centerX, float centerZ, float innerLimit, float outerLimit, float smoothFactor) {
        int size = heights.GetLength(0);
        float[,] smoothedHeights = new float[size, size];
        float innerLimitSqr = innerLimit * innerLimit;
        float outerLimitSqr = outerLimit * outerLimit;
        
        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                smoothedHeights[z, x] = heights[z, x];
            }
        }

        for (int x = 1; x < size - 1; x++) {
            for (int z = 1; z < size - 1; z++) {
                float distSqr = (x - centerX) * (x - centerX) + (z - centerZ) * (z - centerZ);

                if (distSqr > innerLimitSqr && distSqr < outerLimitSqr) {
                    float t = (Mathf.Sqrt(distSqr) - innerLimit) / (outerLimit - innerLimit);
                    float localSmoothFactor = smoothFactor * Mathf.SmoothStep(0.5f, 1.0f, t);

                    float sum = heights[z, x] * 2;
                    float count = 2;

                    for (int nx = x-1; nx <= x+1; nx++) {
                        for (int nz = z-1; nz <= z+1; nz++) {
                            if ((nx != x || nz != z) && nx >= 0 && nx < size && nz >= 0 && nz < size) {
                                float nDistSqr = (nx - centerX) * (nx - centerX) + (nz - centerZ) * (nz - centerZ);
                                float weight = nDistSqr > distSqr ? 1.5f : 1.0f;

                                sum += heights[nz, nx] * weight;
                                count += weight;
                            }
                        }
                    }

                    smoothedHeights[z, x] = heights[z, x] * (1 - localSmoothFactor) + (sum / count) * localSmoothFactor;
                }
            }
        }

        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                heights[z, x] = smoothedHeights[z, x];
            }
        }
    }

    private void ApplySmoothingToHeights(float[,] heights, float centerX, float centerZ, float radius, float smoothFactor) {
        int size = heights.GetLength(0);
        float[,] smoothedHeights = new float[size, size];
        float radiusSqr = radius * radius;
    
        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                smoothedHeights[z, x] = heights[z, x];
            }
        }
    
        for (int x = 1; x < size - 1; x++) {
            for (int z = 1; z < size - 1; z++) {
                float distSqr = (x - centerX) * (x - centerX) + (z - centerZ) * (z - centerZ);
            
                if (distSqr <= radiusSqr) {
                    float localSmoothFactor = smoothFactor;
                
                    float sum = heights[z, x] * 2;
                    float count = 2;
                
                    for (int nx = x-1; nx <= x+1; nx++) {
                        for (int nz = z-1; nz <= z+1; nz++) {
                            if ((nx != x || nz != z) && nx >= 0 && nx < size && nz >= 0 && nz < size) {
                                sum += heights[nz, nx];
                                count++;
                            }
                        }
                    }
                
                    smoothedHeights[z, x] = heights[z, x] * (1 - localSmoothFactor) + (sum / count) * localSmoothFactor;
                }
            }
        }
    
        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                heights[z, x] = smoothedHeights[z, x];
            }
        }
    }

    private void SmoothCraterOuterEdges(float[,] heights, float centerX, float centerZ, float sqrInnerLimit, float sqrOuterLimit, float smoothFactor) {
        int size = heights.GetLength(0);
        float[,] smoothedHeights = new float[size, size];

        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                smoothedHeights[z, x] = heights[z, x];
            }
        }

        for (int x = 2; x < size - 2; x++) {
            for (int z = 2; z < size - 2; z++) {
                float sqrDist = (x - centerX) * (x - centerX) + (z - centerZ) * (z - centerZ);

                if (sqrDist > sqrInnerLimit && sqrDist < sqrOuterLimit) {
                    float sum = heights[z, x] * 4;
                    float count = 4;

                    sum += heights[z-1, x] + heights[z+1, x] + heights[z, x-1] + heights[z, x+1];
                    count += 4;

                    sum += heights[z-1, x-1] + heights[z-1, x+1] + heights[z+1, x-1] + heights[z+1, x+1];
                    count += 4;

                    sum += heights[z-2, x] + heights[z+2, x] + heights[z, x-2] + heights[z, x+2];
                    count += 4;

                    sum += heights[z-2, x-1] + heights[z-2, x+1] + heights[z+2, x-1] + heights[z+2, x+1];
                    sum += heights[z-1, x-2] + heights[z+1, x-2] + heights[z-1, x+2] + heights[z+1, x+2];
                    count += 8;

                    float t = (sqrDist - sqrInnerLimit) / (sqrOuterLimit - sqrInnerLimit);
                    float localSmoothFactor = smoothFactor * Mathf.SmoothStep(0.5f, 1.0f, t);

                    smoothedHeights[z, x] = heights[z, x] * (1 - localSmoothFactor) + (sum / count) * localSmoothFactor;
                }
            }
        }

        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                heights[z, x] = smoothedHeights[z, x];
            }
        }
    }
    
    private void SmoothCraterEdges(float[,] heights, float centerX, float centerZ, float sqrRadius, float smoothFactor) {
        int size = heights.GetLength(0);
        float[,] smoothedHeights = new float[size, size];

        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                smoothedHeights[z, x] = heights[z, x];
            }
        }

        for (int x = 1; x < size - 1; x++) {
            for (int z = 1; z < size - 1; z++) {
                float sqrDist = (x - centerX) * (x - centerX) + (z - centerZ) * (z - centerZ);

                if (sqrDist <= sqrRadius) {
                    float localSmoothFactor = smoothFactor;
                    
                    float distRatio = Mathf.Sqrt(sqrDist / sqrRadius);
                    if (distRatio > 0.7f) {
                        localSmoothFactor *= 1.0f + (distRatio - 0.7f) * 1.5f;
                    }
                    
                    localSmoothFactor = Mathf.Min(localSmoothFactor, 0.6f);

                    float sum = heights[z, x] * 4.0f;
                    float totalWeight = 4.0f;
                    
                    sum += heights[z-1, x] * 2.0f + heights[z+1, x] * 2.0f + 
                           heights[z, x-1] * 2.0f + heights[z, x+1] * 2.0f;
                    totalWeight += 8.0f;
                    
                    sum += heights[z-1, x-1] + heights[z-1, x+1] + 
                           heights[z+1, x-1] + heights[z+1, x+1];
                    totalWeight += 4.0f;

                    smoothedHeights[z, x] = heights[z, x] * (1 - localSmoothFactor) + 
                                           (sum / totalWeight) * localSmoothFactor;
                }
            }
        }

        for (int x = 0; x < size; x++) {
            for (int z = 0; z < size; z++) {
                heights[z, x] = smoothedHeights[z, x];
            }
        }
    }
    
    private void PaintExplosionTexture(Vector3 explosionPosition, float radius) {
        float relativeX = explosionPosition.x - _terrain.transform.position.x;
        float relativeZ = explosionPosition.z - _terrain.transform.position.z;

        int alphamapX = Mathf.FloorToInt(relativeX * _alphamapToTerrainX);
        int alphamapZ = Mathf.FloorToInt(relativeZ * _alphamapToTerrainZ);

        int textureRadius = Mathf.CeilToInt(radius * _alphamapToTerrainX);
        int textureSize = textureRadius * 2 + 1;

        int startX, startZ;

        if (alphamapX - textureRadius < 0 || 
            alphamapZ - textureRadius < 0 ||
            alphamapX + textureRadius >= _terrainData.alphamapWidth ||
            alphamapZ + textureRadius >= _terrainData.alphamapHeight) {

            startX = Mathf.Max(0, alphamapX - textureRadius);
            startZ = Mathf.Max(0, alphamapZ - textureRadius);
            int endX = Mathf.Min(_terrainData.alphamapWidth - 1, alphamapX + textureRadius);
            int endZ = Mathf.Min(_terrainData.alphamapHeight - 1, alphamapZ + textureRadius);

            textureSize = Mathf.Max(endX - startX, endZ - startZ);
            alphamapX = startX + textureSize / 2;
            alphamapZ = startZ + textureSize / 2;

            if (textureSize <= 2) return;
        }

        startX = Mathf.Max(0, alphamapX - textureSize/2);
        startZ = Mathf.Max(0, alphamapZ - textureSize/2);

        if (startX + textureSize >= _terrainData.alphamapWidth)
            textureSize = _terrainData.alphamapWidth - startX - 1;

        if (startZ + textureSize >= _terrainData.alphamapHeight)
            textureSize = _terrainData.alphamapHeight - startZ - 1;

        if (textureSize <= 0) return;

        float[,,] alphaMaps = _terrainData.GetAlphamaps(startX, startZ, textureSize, textureSize);

        float centerX = alphamapX - startX;
        float centerZ = alphamapZ - startZ;

        float sqrRadius = textureRadius * textureRadius;

        float offsetX = Random.Range(-0.1f, 0.1f) * textureRadius;
        float offsetZ = Random.Range(-0.1f, 0.1f) * textureRadius;
        float ellipseRatio = Random.Range(0.85f, 1.15f);
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        bool modified = false;

        for (int x = 0; x < textureSize; x++) {
            for (int z = 0; z < textureSize; z++) {
                float distX = x - centerX + offsetX;
                float distZ = z - centerZ + offsetZ;

                float rotatedX = distX * Mathf.Cos(randomAngle) - distZ * Mathf.Sin(randomAngle);
                float rotatedZ = distX * Mathf.Sin(randomAngle) + distZ * Mathf.Cos(randomAngle);

                float sqrDist = (rotatedX * rotatedX) / (ellipseRatio * ellipseRatio) + (rotatedZ * rotatedZ);

                if (sqrDist <= sqrRadius) {
                    float distRatio = Mathf.Sqrt(sqrDist / sqrRadius);

                    float intensity;

                    if (distRatio < 0.6f) {
                        intensity = 1.0f;
                        intensity *= Random.Range(0.95f, 1.0f);
                    } else {
                        intensity = 1.0f - ((distRatio - 0.6f) / 0.4f);
                        intensity *= Random.Range(0.75f, 1.15f);
                    }

                    intensity = Mathf.Pow(intensity, 0.8f);

                    if (Random.value < 0.15f) {
                        intensity = Mathf.Min(intensity * 1.2f, 1.0f);
                    }

                    float currentCraterValue = alphaMaps[z, x, craterTextureLayer];
                    alphaMaps[z, x, craterTextureLayer] = Mathf.Max(
                        currentCraterValue, 
                        Mathf.Lerp(currentCraterValue, 1.0f, intensity * 0.9f)
                    );

                    float totalWeight = 0;
                    for (int l = 0; l < alphaMaps.GetLength(2); l++) {
                        totalWeight += alphaMaps[z, x, l];
                    }

                    if (totalWeight > 1.0f) {
                        float normalizer = 1.0f / totalWeight;
                        for (int l = 0; l < alphaMaps.GetLength(2); l++) {
                            alphaMaps[z, x, l] *= normalizer;
                        }
                    }

                    modified = true;
                }
            }
        }

        if (modified) {
            _terrainData.SetAlphamaps(startX, startZ, alphaMaps);
        }
    }
}