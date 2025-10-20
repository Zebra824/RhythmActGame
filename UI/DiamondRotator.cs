using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DiamondRotator : MonoBehaviour
{
    [Header("旋转小球")]
    public RectTransform ball;           // 小球的UI
    public float rotateRadius = 180f;    // 小球半径
    public float rotateSpeed = 60f;      // 每秒旋转角度

    [Header("菱形数据")]
    public List<RectTransform> diamonds; // 存放大/小菱形
    public float triggerThreshold = 5f;  // 角度差容忍范围

    [Header("特效Prefab")]
    public GameObject effectPrefab;      // 特效预制体

    private float currentAngle = 0f;

    void Update()
    {
        // 顺时针旋转（角度累加）
        currentAngle += rotateSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        // 小球位置
        float rad = currentAngle * Mathf.Deg2Rad;
        ball.anchoredPosition = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * rotateRadius;

        // 检测是否经过某个菱形
        foreach (var diamond in diamonds)
        {
            if (diamond == null) continue;

            // 计算菱形角度
            Vector2 dir = diamond.anchoredPosition.normalized;
            float diamondAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            if (diamondAngle < 0) diamondAngle += 360f;

            // 对比小球角度
            if (Mathf.Abs(Mathf.DeltaAngle(currentAngle, diamondAngle)) < triggerThreshold)
            {
                TriggerEffect(diamond.position);
            }
        }
    }

    void TriggerEffect(Vector3 position)
    {
        // 生成特效（屏幕UI下可以用WorldToScreenPoint）
        GameObject effect = Instantiate(effectPrefab, position, Quaternion.identity, transform.parent);
        Destroy(effect, 1.5f); // 1.5秒后销毁
    }
}
