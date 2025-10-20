using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossBattlePanel : PanelBase
{
    public Slider hpSlider;
    public Slider toughnessSlider;

    private void Awake()
    {
        EventManager.Instance.AddListener<float, float>(EventType.BossInitialization,OnBossInitialization);
        EventManager.Instance.AddListener<float>(EventType.BossHPChange, OnBossHPChange);
        EventManager.Instance.AddListener<float>(EventType.BossToughnessChange,  OnBossToughnessChange);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDisable()
    {
        EventManager.Instance.RemoveListener<float, float>(EventType.BossInitialization,OnBossInitialization);
        EventManager.Instance.RemoveListener<float>(EventType.BossHPChange, OnBossHPChange);
        EventManager.Instance.RemoveListener<float>(EventType.BossToughnessChange,  OnBossToughnessChange);
    }

    private void OnBossInitialization(float maxHP, float maxToughness)
    {
        hpSlider.maxValue = maxHP;
        hpSlider.value = maxHP;
        toughnessSlider.maxValue = maxToughness;
        toughnessSlider.value = maxToughness;
    }

    private void OnBossHPChange(float hp)
    {
        hpSlider.value = Mathf.Clamp(hp, 0, hpSlider.maxValue);
    }

    private void OnBossToughnessChange(float toughness)
    {
        toughnessSlider.value = Mathf.Clamp(toughness, 0, toughnessSlider.maxValue);
    }
}
