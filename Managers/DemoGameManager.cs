using UnityEngine;
using RhythmActGame.Audio.Runtime;

public class DemoGameManager : SingletonMonoBase<DemoGameManager>
{
    [Header("Debug Music Controls")]
    public KeyCode debugPlayKey = KeyCode.Alpha1;
    public KeyCode debugPauseKey = KeyCode.Alpha2;
    public KeyCode debugStopKey = KeyCode.Alpha3;
    
    private CustomCueListener cueListener;
    public GameObject playerPrefab;

    private void Awake()
    {
        //Instantiate(playerPrefab);
    }
    
    void Start()
    {
        // 获取音频管理器
        cueListener = FindObjectOfType<CustomCueListener>();
        
        if (cueListener == null)
        {
            Debug.LogError("CustomCueListener not found in scene!");
            return;
        }
        
        Debug.Log("Demo Game Manager initialized.");
        Debug.Log("Debug Music Controls: 1=Play, 2=Pause/Resume, 3=Stop");
    }
    
    void Update()
    {
        // Debug音乐控制 - 使用CustomCueListener
        if (Input.GetKeyDown(debugPlayKey))
        {
            Debug.Log("Debug: Playing music with enhanced callbacks (Key 1)");
            cueListener.PlayMusicWithCallbacks();
        }
        
        if (Input.GetKeyDown(debugPauseKey))
        {
            Debug.Log("Debug: Toggle pause/resume music (Key 2)");
            cueListener.TogglePause();
        }
        
        if (Input.GetKeyDown(debugStopKey))
        {
            Debug.Log("Debug: Stopping music (Key 3)");
            cueListener.StopMusic();
        }
    }
    
}
