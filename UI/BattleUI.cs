using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 负责管理玩家血量，头像动画
/// </summary>
public class BattleUI : PanelBase
{
    public GameObject avatar;
    public Transform hpPanel;
    public float maxHP;
    
    public List<GameObject> emptyHPList;
    private List<GameObject> _HPList;
    private float _currentHP;
    
    private void Awake()
    {
        EventManager.Instance.AddListener(EventType.MusicStart, PlayAvatarAnim);
        EventManager.Instance.AddListener<float>(EventType.PlayerHPChange, OnPlayerHPChange);
    }

    // Start is called before the first frame update
    private void Start()
    {
        emptyHPList = new List<GameObject>();
        _HPList = new List<GameObject>();
        _currentHP = maxHP;
        
        foreach (Transform child in hpPanel)
        {
            Transform empty = child.Find("emptyhp");
            if (empty != null)
            {
                emptyHPList.Add(empty.gameObject);
            }
            
            Transform HP = child.Find("hp");
            if (HP != null)
            {
                _HPList.Add(HP.gameObject);
            }
        }
    }

    private void Update()
    {
        if (_currentHP <= 0)
        {
            OnPlayerHPChange(4);
        }
    }
    
    private void OnDisable()
    {
        EventManager.Instance.RemoveListener(EventType.MusicStart, PlayAvatarAnim);
        EventManager.Instance.RemoveListener<float>(EventType.PlayerHPChange, OnPlayerHPChange);
    }

    private void PlayAvatarAnim()
    {
        
    }

    private void OnPlayerHPChange(float hp)
    {
        _currentHP += hp;
        
        for (var i = 0; i < maxHP; i++)
        {
            if (i < _currentHP)
            {
                _HPList[i].SetActive(true);
            }
            else
            {
                _HPList[i].SetActive(false);
            }
        }
    }
}
