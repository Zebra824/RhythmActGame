using UnityEngine;

public class PlayerControllerDiagnostic : MonoBehaviour
{
    [Header("诊断设置")]
    public bool enableDebugLogs = true;
    
    private void Awake()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[PlayerControllerDiagnostic] Awake called - PlayerController诊断开始");
            
            // 检查PlayerController组件
            var playerController = GetComponent<PlayerController>();
            if (playerController != null)
            {
                Debug.Log("[PlayerControllerDiagnostic] PlayerController组件找到");
            }
            else
            {
                Debug.LogError("[PlayerControllerDiagnostic] PlayerController组件未找到！");
                return;
            }
            
            // 检查必要的组件
            CheckComponents();
        }
    }
    
    private void Start()
    {
        if (enableDebugLogs)
        {
            Debug.Log("[PlayerControllerDiagnostic] Start called");
            CheckComponents();
        }
    }
    
    private void CheckComponents()
    {
        Debug.Log("[PlayerControllerDiagnostic] === 组件检查开始 ===");
        
        // 检查GameObject状态
        Debug.Log($"[PlayerControllerDiagnostic] GameObject Active: {gameObject.activeInHierarchy}");
        Debug.Log($"[PlayerControllerDiagnostic] GameObject Name: {gameObject.name}");
        Debug.Log($"[PlayerControllerDiagnostic] GameObject Tag: {gameObject.tag}");
        
        // 检查各个组件
        var rigidbody = GetComponent<Rigidbody2D>();
        Debug.Log($"[PlayerControllerDiagnostic] Rigidbody2D: {(rigidbody != null ? "✓" : "✗")}");
        
        var animator = GetComponent<Animator>();
        Debug.Log($"[PlayerControllerDiagnostic] Animator: {(animator != null ? "✓" : "✗")}");
        if (animator != null)
        {
            Debug.Log($"[PlayerControllerDiagnostic] Animator Enabled: {animator.enabled}");
            Debug.Log($"[PlayerControllerDiagnostic] Animator Controller: {(animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "null")}");
        }
        
        var spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log($"[PlayerControllerDiagnostic] SpriteRenderer: {(spriteRenderer != null ? "✓" : "✗")}");
        
        var collider = GetComponent<Collider2D>();
        Debug.Log($"[PlayerControllerDiagnostic] Collider2D: {(collider != null ? "✓" : "✗")}");
        
        // 检查PlayerController的引用
        var playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            Debug.Log($"[PlayerControllerDiagnostic] PlayerController.m_rig: {(playerController.m_rig != null ? "✓" : "✗")}");
            Debug.Log($"[PlayerControllerDiagnostic] PlayerController.m_anim: {(playerController.m_anim != null ? "✓" : "✗")}");
            Debug.Log($"[PlayerControllerDiagnostic] PlayerController.m_transform: {(playerController.m_transform != null ? "✓" : "✗")}");
            Debug.Log($"[PlayerControllerDiagnostic] PlayerController.m_actionAsset: {(playerController.m_actionAsset != null ? "✓" : "✗")}");
        }
        
        Debug.Log("[PlayerControllerDiagnostic] === 组件检查结束 ===");
    }
    
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private void OnGUI()
    {
        if (!enableDebugLogs) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("PlayerController 诊断信息", GUI.skin.box);
        GUILayout.Label($"GameObject: {gameObject.name}");
        GUILayout.Label($"Active: {gameObject.activeInHierarchy}");
        
        var playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            GUILayout.Label("PlayerController: ✓");
            GUILayout.Label($"Rigidbody2D: {(playerController.m_rig != null ? "✓" : "✗")}");
            GUILayout.Label($"Animator: {(playerController.m_anim != null ? "✓" : "✗")}");
        }
        else
        {
            GUILayout.Label("PlayerController: ✗");
        }
        
        if (GUILayout.Button("重新检查组件"))
        {
            CheckComponents();
        }
        
        GUILayout.EndArea();
    }
}

