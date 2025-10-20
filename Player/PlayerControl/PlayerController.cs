using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using RhythmActGame.Audio.Runtime;
using UnityEngine.UI;

public interface IPlayerController
{
    public InputBase input { get; }
    public InvokerBase invoker { get; }
    public RequestReceiverBase receiver {  get; }
    public RequestHandlerBase requestHandler { get; }
    public BehaviourBase behaviour {  get; }
    public StateHanderBase stateHander {  get; }
    public MovementBase movement { get; }
    public IBeat beat { get; }
}
public class PlayerController : MonoBehaviour, IPlayerController
{
    public InputBase input { get; private set; }
    public InvokerBase invoker { get; private set; }
    public RequestReceiverBase receiver { get; private set; }
    public RequestHandlerBase requestHandler { get; private set; }
    public BehaviourBase behaviour { get; private set; }
    public StateHanderBase stateHander { get; private set; }
    public MovementBase movement { get; private set; }
    public IBeat beat { get; private set; }
    public Collider2D m_weaponCollider;

    public Rigidbody2D m_rig;
    public Transform m_transform;
    public Animator m_anim;
    public InputActionAsset m_actionAsset;
    [SerializeField] private PlayerControllerData _data;
    private FramePause _framePause;
    public bool showCollider;
    //public Image AttackCount;
    
    private bool _isAttack = false;
    private bool _isInvincible = false;
    private bool _onGround = false;
    private bool _canMove = true;
    private Vector2 _hitBackDir  = Vector2.zero;
    
    #region 玩家属性
    private float _dashTimer;
    
    public float maxHP = 4;
    private float currentHP;
    #endregion

    // Demo音频管理器引用
    private CustomCueListener demoAudioManager;

    private void Awake()
    {
        m_rig = GetComponent<Rigidbody2D>();
        m_transform = GetComponent<Transform>();
        m_anim = GetComponent<Animator>();

        beat = new ConductorBeat();
        behaviour = new BehaviourTest(this);
        stateHander = new StateHanderTest();
        movement = new MovementTest(m_rig, m_transform, m_anim, stateHander, _data);
        requestHandler = new RequestHandlerTest(beat);
        receiver = new RequestReceiverTest(behaviour, requestHandler, this);
        invoker = new InvokerTest(receiver, beat);
        input = new InputTest(invoker, m_actionAsset);
        _framePause = new FramePause(m_anim, m_rig);

        stateHander.Init();
        movement.SetInput(input);
        
        //获取Demo音频管理器
        demoAudioManager = FindObjectOfType<CustomCueListener>();
    }

    private void Start()
    {
        currentHP = maxHP;
        EventManager.Instance.AddListener(EventType.BeatStart, OnBeat);
    }

    private void OnDisable()
    {
        if (input != null)
            input.Disable();
    }

    private void OnDestroy()
    {
        EventManager.Instance.RemoveListener(EventType.BeatStart, OnBeat);
    }

    private void Update()
    {
        // ConductorBeat 由 MusicConductor 事件驱动，无需手动更新
        if (input != null)
        {
            input.Update();
        }
        if (invoker != null)
        {
            invoker.Update();
        }
        if (requestHandler != null)
        {
            requestHandler.Update();
            // 清理WwiseBeat资源
            if (beat is WwiseBeat wwiseBeat)
            {
                wwiseBeat.Cleanup();
            }
            // 清理Demo音频事件
        }
        if (movement != null)
        {
            movement.Update();
        }

        // if (_data.CurAttackCount == 0)
        // {
        //     AttackCount.gameObject.SetActive(false);
        // }
        // else
        // {
        //     AttackCount.gameObject.SetActive(true);
        // }
    }
    private void FixedUpdate()
    {
        if (movement != null)
        {
            movement.FixedUpdate();
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        { 
            var state = (StateHanderTest) stateHander;
            state.onGround = true;
            m_rig.velocity = new Vector2(m_rig.velocity.x, 0);
            _data.JumpCount = _data.MaxJumpCount;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        { 
            var state = (StateHanderTest) stateHander;
            state.onGround = true;
            _data.JumpCount = _data.MaxJumpCount;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            var state = (StateHanderTest) stateHander;
            state.onGround = false;
            _data.JumpCount--;
        }
    }
    
    public void GetHurt(Vector3 sourceTransform)
    {
        if (_isInvincible) return;
        _hitBackDir= (transform.position - sourceTransform).normalized;
        receiver.RequestReceive(RequestID.Hurt);
        EventManager.Instance.Invoke<float>(EventType.PlayerHPChange, -1);
    }

    public void OnHurtEnd()
    {
        MovementTest move = (MovementTest)movement;
        move.isStopHorizontalInput = false;
    }

    public void Dash()
    {
        m_anim.SetTrigger("Dash");
        _isInvincible  = true;
        StartCoroutine(OnDash());
    }

    public void Jump()
    {
        StartCoroutine(OnJump());
    }

    private IEnumerator OnDash()
    {
        StartCoroutine(StartDashTimer());
        var gravityScale = m_rig.gravityScale;
        m_rig.gravityScale = 0;
        var move = (MovementTest)movement;
        move.isStopHorizontalInput = true;
        move.canDash = false;

        while (_dashTimer <= _data.DashTime)
        {
            float t = _dashTimer / _data.DashTime;
            float mul = _data.DashCurve.Evaluate(t);
            m_rig.velocity = new Vector2 (move.FacingDir.x * _data.DashSpeed * mul, 0);
            yield return new WaitForFixedUpdate();
        }

        _dashTimer = 0f;
        move.isStopHorizontalInput = false;
        var state =  (StateHanderTest) stateHander;
        state.state &= ~PlayerState.PlayerStateID.dash;
        m_rig.gravityScale = gravityScale;
        m_rig.velocity = new Vector2(m_rig.velocity.x, -_data.FallForce);
        _isInvincible = false;
        
        yield return new WaitForSeconds(_data.DashCoolDown);
        move.canDash = true;
    }

    private IEnumerator StartDashTimer()
    {
        while (_dashTimer <= _data.DashTime)
        {
            _dashTimer += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator OnJump()
    {
        m_rig.velocity = _data.JumpDirection * _data.JumpForce;
        
        yield return new WaitForSeconds(_data.MinJumpTime);
        
        float timer = 0f;
        var inputTest = (InputTest)input;
        while (inputTest.GetInputData<InputDataTest>().isJumpKeyPressed && timer < _data.MaxJumpTime - _data.MinJumpTime)
        {
            m_rig.velocity = _data.JumpDirection * _data.JumpForce;
            yield return new WaitForFixedUpdate();
            timer += Time.fixedDeltaTime;
        }
        
        m_rig.velocity = new Vector2(m_rig.velocity.x, -_data.FallForce);
        StateHanderTest state = (StateHanderTest) stateHander;
        state.state &= ~PlayerState.PlayerStateID.jump;
    }

    public void IsAttackTrue()
    {
        _isAttack = true;
    }

    public void IsAttackFalse()
    {
        _isAttack = false;
    }

    public void IsInvincibleFalse()
    {
        _isInvincible = false;
    }

    private void OnBeat()
    {
        _data.CurAttackCount++;
    }

    #region 属性

    public PlayerControllerData Data
    {
        get => _data;
    }
    public Vector2 HitBackDir
    {
        get => _hitBackDir;
    }
    
    public bool CanMove
    {
        get { return _canMove;}
        set { _canMove=value; }
    }
    
    public FramePause FramePause
    {
        get { return _framePause; }
    }

    public bool IsAttack
    {
        get { return _isAttack; }
        set { _isAttack = value; }
    }

    public bool IsInvincible
    {
        get {return _isInvincible; }
        set { _isInvincible = value; }
    }

    public bool OnGround
    {
        get { return _onGround; }
        set { _onGround = value; }
    }

    #endregion

    #region Gizmos
    private void OnDrawGizmos()
    {
        if (!showCollider) return;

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
    #endregion
}
