using UnityEngine;
using RhythmActGame.Audio.Runtime;

/// <summary>
/// Wwise集成的节拍系统 - 替代ConductorBeat
/// 通过订阅WwiseManager的节拍事件来同步节拍状态
/// </summary>
public class WwiseBeat : IBeat
{
    public bool isBeat { get; set; }
    
    private bool wasInitialized = false;
    
    public WwiseBeat()
    {
        Initialize();
    }
    
    private void Initialize()
    {
        if (wasInitialized) return;
        
        // 订阅WwiseManager的节拍事件
        WwiseManager.OnBeat += OnBeatReceived;
        wasInitialized = true;
    }
    
    private void OnBeatReceived(int beatNumber, double dspTime)
    {
        // 设置节拍标志，通常在下一帧会被消费
        isBeat = true;
    }
    
    /// <summary>
    /// 清理资源，取消事件订阅
    /// </summary>
    public void Cleanup()
    {
        if (wasInitialized)
        {
            WwiseManager.OnBeat -= OnBeatReceived;
            wasInitialized = false;
        }
    }
    
    ~WwiseBeat()
    {
        Cleanup();
    }
}
