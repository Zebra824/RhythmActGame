using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControllerData : ScriptableObject
{
    [Header("移动")]
    [SerializeField] private float _moveSpeed;
    
    [Header("战斗")]
    [SerializeField] private float _attackRange;
}
