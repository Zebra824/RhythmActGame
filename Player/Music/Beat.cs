using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBeat
{
    public bool isBeat { get; set; }
}
public class Beat:IBeat
{
    public bool isBeat { get; set; }

    // 以bpm为120为例，每0.5秒为一个节拍，在每个节拍的前0.1秒内isBeat为true，其余时间为false
    private float bpm = 120f;
    private float beatInterval;
    private float beatTrueDuration = 0.1f;
    private float timer = 0f;

    public Beat()
    {
        beatInterval = 60f / bpm;
        isBeat = false;
    }

    public void Update(float deltaTime)
    {
        timer += deltaTime;
        if (timer >= beatInterval)
        {
            timer -= beatInterval;
        }

        if (timer >= beatInterval - beatTrueDuration)
        {
            isBeat = true;
            //Debug.Log("节拍开始");
        }
        else
        {
            isBeat = false;
            //Debug.Log("节拍结束");
        }
    }
}
