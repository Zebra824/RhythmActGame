using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITrail : MaskableGraphic
{
    [Header("Trail 设置")]
    public RectTransform target;        // 拖尾的目标UI
    public float pointLifeTime = 0.5f;  // 每个点的生存时间
    public float minVertexDistance = 5f; // 两点最小距离
    public float trailWidth = 10f;      // 拖尾宽度

    private List<TrailPoint> points = new List<TrailPoint>();
    private Vector2 lastPos;

    protected override void Awake()
    {
        base.Awake();
        if (target == null)
            target = GetComponent<RectTransform>();
        if (target != null)
            lastPos = target.anchoredPosition;
    }

    void Update()
    {
        if (target == null) return;

        Vector2 currentPos = target.anchoredPosition;

        // 移动才添加点
        if (Vector2.Distance(currentPos, lastPos) > minVertexDistance)
        {
            points.Add(new TrailPoint(currentPos, Time.time));
            lastPos = currentPos;
        }

        // 移除过期点
        points.RemoveAll(p => Time.time - p.time > pointLifeTime);

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (points.Count < 2) return;

        float now = Time.time;

        for (int i = 0; i < points.Count - 1; i++)
        {
            TrailPoint p1 = points[i];
            TrailPoint p2 = points[i + 1];

            float age1 = (now - p1.time) / pointLifeTime;
            float age2 = (now - p2.time) / pointLifeTime;

            Color32 c1 = color; c1.a = (byte)(color.a * (1 - age1) * 255);
            Color32 c2 = color; c2.a = (byte)(color.a * (1 - age2) * 255);

            Vector2 dir = (p2.pos - p1.pos).normalized;
            Vector2 normal = new Vector2(-dir.y, dir.x) * trailWidth * 0.5f;

            Vector2 v1 = p1.pos + normal;
            Vector2 v2 = p1.pos - normal;
            Vector2 v3 = p2.pos + normal;
            Vector2 v4 = p2.pos - normal;

            int startIndex = vh.currentVertCount;

            vh.AddVert(v1, c1, Vector2.zero);
            vh.AddVert(v2, c1, Vector2.zero);
            vh.AddVert(v3, c2, Vector2.zero);
            vh.AddVert(v4, c2, Vector2.zero);

            vh.AddTriangle(startIndex, startIndex + 2, startIndex + 1);
            vh.AddTriangle(startIndex + 2, startIndex + 3, startIndex + 1);
        }
    }

    private class TrailPoint
    {
        public Vector2 pos;
        public float time;
        public TrailPoint(Vector2 pos, float time)
        {
            this.pos = pos;
            this.time = time;
        }
    }
}
