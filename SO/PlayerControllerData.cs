using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerControllerData", menuName = "Game Data/Player Controller Data")]
public class PlayerControllerData : ScriptableObject
{
    [Header("移动参数")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _accelerationTime;
    [SerializeField] private float _decelerationTime;
    [SerializeField] private AnimationCurve _accCurve;
    [SerializeField] private AnimationCurve _decCurve;
    
    [Header("跳跃参数")]
    [SerializeField] private int _maxJumpCount;
    [SerializeField] private int _jumpCount;
    [SerializeField] private Vector2 _jumpDirection = Vector2.up;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _maxJumpTime;
    [SerializeField] private float _minJumpTime;
    [SerializeField] private float _fallForce;
    [SerializeField] private AnimationCurve _jumpCurve;
    
    [Header("冲刺参数")]
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashTime;
    [SerializeField] private float _dashCoolDown;
    [SerializeField] private AnimationCurve _dashCurve;
    
    [Header("战斗参数")]
    [SerializeField] private float _attackRange;
    [SerializeField] private float _knockbackForce;
    [SerializeField] private int _maxAttackCount;
    [SerializeField] private int _currentAttackCount;

    private void OnEnable()
    {
        _currentAttackCount = _maxAttackCount;
    }

    #region 属性

    public int CurAttackCount
    {
        get => _currentAttackCount;
        set => _currentAttackCount = Mathf.Clamp(value, 0, _maxAttackCount);
    }

    public int MaxAttackCount
    {
        get => _maxAttackCount;
    }
    
    public float KnockbackForce
    {
        get { return _knockbackForce; }
    }

    public float AttackRange
    {
        get { return _attackRange; }
    }

    public int JumpCount
    {
        get { return _jumpCount; }
        set { _jumpCount = value; }
    }
    
    public int MaxJumpCount
    {
        get { return _maxJumpCount; }
    }
    public AnimationCurve JumpCurve => _jumpCurve;
    public AnimationCurve DashCurve
    {
        get { return _dashCurve; }
        set { _dashCurve = value; }
    }
    
    public AnimationCurve DecCurve
    {
        get { return _decCurve; }
        set { _decCurve = value; }
    }
    public AnimationCurve AccCurve
    {
        get { return _accCurve; }
        set { _accCurve = value; }
    }

    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }

    public float AccelerationTime
    {
        get { return _accelerationTime; }
        set { _accelerationTime = value; }
    }

    public float DecelerationTime
    {
        get { return _decelerationTime; }
        set { _decelerationTime = value; }
    }

    public float JumpForce
    {
        get { return _jumpForce; }
        set { _jumpForce = value; }
    }

    public Vector2 JumpDirection
    {
        get { return _jumpDirection; }
        set { _jumpDirection = value; }
    }

    public float MaxJumpTime
    {
        get { return _maxJumpTime; }
        set { _maxJumpTime = value; }
    }

    public float MinJumpTime
    {
        get { return _minJumpTime; }
    }

    public float FallForce
    {
        get { return _fallForce; }
        set { _fallForce = value; }
    }

    public float DashSpeed
    {
        get { return _dashSpeed; }
        set { _dashSpeed = value; }
    }

    public float DashTime
    {
        get { return _dashTime; }
        set { _dashTime = value; }
    }

    public float DashCoolDown
    {
        get { return _dashCoolDown; }
        set { _dashCoolDown = value; }
    }

    #endregion
}
