using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EnemyFragments : MonoBehaviour
{
    [SerializeField] private int health = 1;
    [SerializeField] private bool healthDamage;
    
    [SerializeField] private Artillery artillery;
    
    [Space]
    
    [SerializeField] private UnityEvent dieEvent;
    [SerializeField] private UnityEvent damageEvent;

    [Space]

    [SerializeField] private YG_MaterialChanger[] materialsList;
    
    public bool Broken => Die || Fragments.Length > 0 && Fragments.All(x => x && x.Broken);
    
    private RTC_Fragments[] _fragments;
    private RTC_Fragments[] Fragments {
        get {
            if (_fragments.IsNull()) {
                _fragments = GetComponentsInChildren<RTC_Fragments>(true);
                foreach (var x in _fragments)
                    x.OnBroken += OnBroke;
            }
            
            return _fragments;
        }
    }

    private bool _die;

    private bool _invoked;
    
    public bool Die {
        get => _die;
        set {
            _die = value;
            OnBroke();
        }
    }

    public Action OnBroken;

    public void Damage(int value) {
        if (!healthDamage || Die) return;
        
        health -= value;

        if (health <= 0) {
            health = 0;
            Die = true;
        } else {
            damageEvent?.Invoke();
        }
    }

    private void OnBroke() {
        if (!_invoked)
            dieEvent?.Invoke();
        OnBroken?.Invoke();
        
        if (artillery) artillery.Die();
        
        foreach (var x in materialsList)
            x.NextMaterial();
        
        if (TryGetComponent(out YG_Vehicle vehicle)) {
            vehicle.ActiveController = false;
            vehicle.ResetAll();
            Destroy(vehicle);
        }

        _invoked = true;
    }
}