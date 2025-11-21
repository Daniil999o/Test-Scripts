using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class ConvoiPlayerChecker : MonoBehaviour
{
    private Transform _player;
    private HashSet<Transform> _friends;

    private float _timer;

    private bool _active = true;
    
    private void Awake() {
        _player = FindFirstObjectByType<Tank>(FindObjectsInactive.Include).transform;
        _friends = FindObjectsByType<Friend>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Select(x => x.transform).ToHashSet();
    }

    private void Update() {
        if (!_active || YG_GameMenu.Paused) return;

        if (_timer <= 0f)
            CheckConvoiDistance();
        else
            _timer -= Time.deltaTime;
    }

    private void CheckConvoiDistance() {
        _timer = 0.1f;
        
        foreach (var x in _friends) {
            if (Vector3.Distance(_player.position, x.position) < 200f)
                return;
        }
        
        _active = false;
        FindFirstObjectByType<GameInfo>().CustomEndLevel("ВЫ БРОСИЛИ КОНВОЙ!");
    }
}