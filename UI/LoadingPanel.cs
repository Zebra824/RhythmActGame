using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    public float totalAnimTime;
    public float firstAnimTime;
    public float firstAnimPauseTime;
    public Image sliderFilledArea;
    public RawImage background;
    public Vector2 speed;// 移动速度
    private Vector2 offset = Vector2.zero;
    
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AnimateSlider());
        
        // 确保背景纹理的Wrap Mode设置为Repeat
        if (background != null && background.texture != null)
        {
            background.texture.wrapMode = TextureWrapMode.Repeat;
        }
    }

    private void Update()
    {
        if (background != null)
        {
            // 更新偏移量
            offset += speed * Time.deltaTime;
            
            // 重要：让偏移量循环，防止数值过大
            offset.x = offset.x % 1.0f;
            offset.y = offset.y % 1.0f;
            
            // 处理负值的情况
            if (offset.x < 0) offset.x += 1.0f;
            if (offset.y < 0) offset.y += 1.0f;
            
            // 应用到UV坐标
            Rect uvRect = background.uvRect;
            uvRect.x = offset.x;
            uvRect.y = offset.y;
            background.uvRect = uvRect;
        }
    }

    private IEnumerator AnimateSlider()
    {
        if (sliderFilledArea == null || totalAnimTime <= 0f)
            yield break;

        sliderFilledArea.fillAmount = 0f;

        float firstFraction = 0f;
        if (totalAnimTime > 0f)
            firstFraction = firstAnimTime / totalAnimTime;
        firstFraction = Mathf.Clamp01(firstFraction);

        // 1. Fill from 0 to firstFraction in firstAnimTime seconds.
        float elapsed = 0f;
        while (elapsed < firstAnimTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, firstAnimTime));
            sliderFilledArea.fillAmount = Mathf.Lerp(0f, firstFraction, t);
            yield return null;
        }
        sliderFilledArea.fillAmount = firstFraction;

        // 2. Pause for firstAnimPauseTime seconds.
        if (firstAnimPauseTime > 0f)
            yield return new WaitForSeconds(firstAnimPauseTime);

        // 3. Fill from firstFraction to 1 in the remaining time.
        float remainingTime = totalAnimTime - firstAnimTime - firstAnimPauseTime;
        if (remainingTime > 0f)
        {
            elapsed = 0f;
            while (elapsed < remainingTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, remainingTime));
                sliderFilledArea.fillAmount = Mathf.Lerp(firstFraction, 1f, t);
                yield return null;
            }
        }
        sliderFilledArea.fillAmount = 1f;
        SceneManager.LoadScene("AudioScene");
    }

}
