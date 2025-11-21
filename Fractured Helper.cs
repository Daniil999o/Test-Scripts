using UnityEngine;

public class FracturedHelper : MonoBehaviour
{
    public void CheckDetaches() {
        foreach (var x in GetComponentsInChildren<Light>())
            Destroy(x);
    }
}