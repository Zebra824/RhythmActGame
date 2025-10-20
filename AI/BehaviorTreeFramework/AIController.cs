using System.Collections;
using System.Collections.Generic;
using MyBehaviorTree;
using UnityEngine;

public enum EnemyState
{
    None = 0,
    Idle = 1,
    Move = 1 << 1,
    Dash = 1 << 2,
    NormalAttack = 1 << 3

}

public abstract class AIController : MonoBehaviour
{
    public Blackboard bb;
    [SerializeField]
    protected float m_speed;
    [SerializeField]
    protected float m_attackRange;
    [SerializeField]
    protected float _poise;
    protected float _currentPoise;
    [SerializeField] protected float _maxHP;
    protected float _currentHP;
    protected bool _isInvincible = false;
    protected BehaviorTree m_behaviorTree;
    protected Animator m_animator;
    protected EnemyState m_state = EnemyState.None;
    // Start is called before the first frame update
    protected virtual void Awake()
    {
        m_animator = GetComponent<Animator>();
        _currentPoise = _poise;
        _currentHP = _maxHP;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public float GetSpeed()
    {
        return m_speed;
    }

    public Animator GetAnimator()
    {
        return m_animator;
    }

    public EnemyState GetEnemyState()
    {
        return m_state;
    }

    public void SetEnemyState(EnemyState state)
    {
        m_state = state;
    }

    public float GetAttackRange()
    {
        return m_attackRange;
    }

    public float GetPoise()
    {
        return _poise;
    }

    public void SetPoise(float poise)
    {
        _poise = poise;
    }

    #region 属性

    public bool IsInvincible
    {
        get => _isInvincible;
        set => _isInvincible = value;
    }

    #endregion
}
