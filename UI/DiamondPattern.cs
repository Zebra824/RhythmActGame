using UnityEngine;
using UnityEngine.UI;

public class DiamondPattern : MonoBehaviour
{
    [Header("素材预制体")]
    public Sprite bigDiamondSprite;
    public Sprite smallDiamondSprite;

    [Header("父级容器(Canvas下的一个空物体)")]
    public RectTransform parent;

    [Header("参数控制")]
    public float bigRadius = 90f;   // 大菱形距中心的距离
    public float smallRadius = 90f; // 小菱形距中心的距离

    void Start()
    {
        GeneratePattern();
    }

    void GeneratePattern()
    {
        // 生成 4 个大菱形
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90; // 0, 90, 180, 270
            CreateDiamond(bigDiamondSprite, bigRadius, angle, 0.8f);
        }

        // 生成 8 个小菱形
        for (int i = 0; i < 12; i++)
        {
            float angle = 30f * (i + 1);
            if (angle % 90 == 0) continue; // 跳过90°的倍数，避免和大菱形重叠
            CreateDiamond(smallDiamondSprite, smallRadius, angle, 0.9f);
        }

    }

    void CreateDiamond(Sprite sprite, float radius, float angle, float scale)
    {
        // 创建UI对象
        GameObject go = new GameObject("Diamond", typeof(Image));
        go.transform.SetParent(parent, false);

        // 设置图片
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.SetNativeSize();

        // 定位
        RectTransform rt = go.GetComponent<RectTransform>();
        float rad = angle * Mathf.Deg2Rad;
        rt.anchoredPosition = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

        // 旋转对齐
        rt.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        // 缩放
        rt.localScale = Vector3.one * scale;
    }
}
