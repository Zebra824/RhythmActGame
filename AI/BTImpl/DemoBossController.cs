using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;

public enum BossBTPhase
{
    None,
    Phase1,
    Phase1To2,
    Phase2
}

public enum AttackType
{
    None = 0,
    Attack1 = 1 << 0,
    Attack3 = 1 << 1,
    Attack4 = 1 << 2,
    Attack1Fast = 1 << 3,
    TPAttack = 1 << 4,
}

public enum MoveType
{
    None = 0,
    ZeroCD = 1 << 0,
    Teleportation = 1 << 1,
    Dash = 1 << 2,
}

public class DemoBossController : AIController
{
    protected BossBTPhase _phase = BossBTPhase.None;
    protected AttackType _attackType = AttackType.None;
    protected MoveType _moveType = MoveType.None;
    protected bool _canMove = true;
    protected BehaviorTree _behaviorTree;

    protected override void Awake()
    {
        base.Awake();
        //m_behaviorTree = new BossBT2(bb, gameObject);
        _behaviorTree = GetComponent<BehaviorTree>();
        //_behaviorTree.PauseWhenDisabled = true;
        BehaviorManager.instance.UpdateInterval = 0;
        EventManager.Instance.AddListener(EventType.MusicPhase1To2, OnMusicPhase1To2);
        EventManager.Instance.AddListener(EventType.StartFight1, OnStartFight1);
        EventManager.Instance.AddListener(EventType.StartFight2, OnStartFight2);
        EventManager.Instance.AddListener(EventType.StartFight3, OnStartFight3);
        EventManager.Instance.AddListener(EventType.SecondFight, OnSecondFight);
        EventManager.Instance.AddListener(EventType.Phase2Part2, OnPhase2Part2);
        EventManager.Instance.AddListener(EventType.Phase2Part3, OnPhase2Part3);
        m_animator.speed = 120f / 120f;
    }

    // Update is called once per frame
    private void Start()
    {
        EventManager.Instance.Invoke<float, float>(EventType.BossInitialization, _maxHP, _poise);
    }

    void FixedUpdate()
    {
        //m_behaviorTree.Run();
        BehaviorManager.instance.Tick();
    }

    protected virtual void OnDisable()
    {
        EventManager.Instance.RemoveListener(EventType.MusicPhase1To2, OnMusicPhase1To2);
        EventManager.Instance.RemoveListener(EventType.StartFight1, OnStartFight1);
        EventManager.Instance.RemoveListener(EventType.StartFight2, OnStartFight2);
        EventManager.Instance.RemoveListener(EventType.StartFight3, OnStartFight3);
        EventManager.Instance.RemoveListener(EventType.SecondFight, OnSecondFight);
        EventManager.Instance.RemoveListener(EventType.Phase2Part2, OnPhase2Part2);
        EventManager.Instance.RemoveListener(EventType.Phase2Part3, OnPhase2Part3);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerCollider"))
        {
            StartCoroutine(DelayAction(0.001f, collision));
        }
    }
    
    IEnumerator DelayAction(float delay, Collider2D collision)
    {
        yield return new WaitForSecondsRealtime(delay); // 等待指定秒数
        Vector3 direction = transform.position;
        collision.GetComponent<PlayerController>().GetHurt(direction);
    }

    private void OnMusicPhase1To2()
    {
        _phase = BossBTPhase.Phase1To2;
    }

    private void OnStartFight1()
    {
        _phase = BossBTPhase.Phase1;
        _attackType |= AttackType.Attack1;
        _moveType = MoveType.Dash;
    }

    private void OnStartFight2()
    {
        _attackType = AttackType.Attack1Fast;
    }

    private void OnStartFight3()
    {
        _attackType = AttackType.Attack1 | AttackType.Attack3;
    }

    private void OnSecondFight()
    {
        _phase = BossBTPhase.Phase2;
        _moveType = MoveType.None;
        _attackType = AttackType.TPAttack | AttackType.Attack4;
    }

    private void OnPhase2Part2()
    {
        _moveType = MoveType.Teleportation | MoveType.Dash;
        _attackType = AttackType.Attack1;
    }

    private void OnPhase2Part3()
    {
        _attackType = AttackType.Attack1 | AttackType.Attack3;
    }

    public void Hurt(Vector2 sourceTransform)
    {
        // if (_currentPoise > 0)
        // {
        //     _currentPoise -= 50;
        //     EventManager.Instance.Invoke<float>(EventType.BossToughnessChange, 0);
        // }
        // else
        // {
        //     _currentHP -= 50;
        //     m_animator.SetTrigger("Hurt");
        //     EventManager.Instance.Invoke<float>(EventType.BossHPChange, 0);
        // }
        // if (_isInvincible) return;
        // _behaviorTree.DisableBehavior();
        // m_animator.SetTrigger("Hurt");
    }

    public void OnHurtEnd()
    {
        _behaviorTree.EnableBehavior();
    }

    public BossBTPhase GetPhase()
    {
        return _phase;
    }

    public void SetPhase(BossBTPhase phase)
    {
        _phase = phase;
    }

    public AttackType AttackType
    {
        get { return _attackType; }
        set { _attackType = value; }
    }

    public MoveType MoveType
    {
        get { return _moveType; }
        set { _moveType = value; }
    }

    public bool CanMove
    {
        get { return _canMove; }
        set { _canMove = value; }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        // 获取当前物体及子物体的所有 Collider2D
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
        {
            if (col == null || !col.enabled) continue;

            // 使用对应 Transform 的 matrix 来正确绘制
            Gizmos.matrix = col.transform.localToWorldMatrix;

            if (col is BoxCollider2D box)
            {
                Gizmos.DrawWireCube(box.offset, box.size);
            }
            else if (col is CircleCollider2D circle)
            {
                Gizmos.DrawWireSphere(circle.offset, circle.radius);
            }
            else if (col is PolygonCollider2D poly)
            {
                Vector2[] points = poly.points;
                for (int i = 0; i < points.Length; i++)
                {
                    Vector2 p1 = points[i];
                    Vector2 p2 = points[(i + 1) % points.Length];
                    Gizmos.DrawLine(p1, p2);
                }
            }
        }
    }
}
