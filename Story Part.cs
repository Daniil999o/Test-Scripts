using System;
using UnityEngine;

public class StoryPart : MonoBehaviour
{
    [SerializeField] private bool broken;

    public bool Broken {
        get => broken;
        set {
            broken = value;
            
            if (broken) OnBroken?.Invoke();
        }
    }
    
    public Action OnBroken;
}