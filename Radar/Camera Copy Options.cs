using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraCopyOptions : MonoBehaviour
{
    [SerializeField] private Camera cameraCopy;

    private Camera _cam;

    private void Awake() {
        _cam = GetComponent<Camera>();
    }
    
    private void LateUpdate() {
        if (cameraCopy.orthographic) {
            _cam.orthographicSize = cameraCopy.orthographicSize;
        } else {
            _cam.fieldOfView = cameraCopy.fieldOfView;
        }
    }
}