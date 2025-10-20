using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class WiseSignal : MonoBehaviour
{
    public TextMeshProUGUI m_text;
    public int maxLines = 10;
    private void Awake()
    {
        EventManager.Instance.AddListener(EventType.NormalAttack, OnAttack1);
        EventManager.Instance.AddListener(EventType.TripleAttack, OnAttack3);
        EventManager.Instance.AddListener(EventType.TP, OnTP);
        EventManager.Instance.AddListener(EventType.ReadyBeat, OnReadyBeat);
    }

    private void OnAttack1()
    {
        m_text.text += "\nNormalAttack";
        string[] lines = m_text.text.Split('\n');
        if (lines.Length > maxLines)
        {
            m_text.text = string.Join("\n", lines.Skip(1).ToArray());
        }
    }

    private void OnAttack3()
    {
        m_text.text += "\nTripleAttack";
        UpdateText();
    }

    private void OnTP()
    {
        m_text.text += "\nTP";
        UpdateText();
    }

    private void OnReadyBeat()
    {
        m_text.text += "\nReadyBeat";
        UpdateText();
    }

    private void UpdateText()
    {
        string[] lines = m_text.text.Split('\n');
        if (lines.Length > maxLines)
        {
            m_text.text = string.Join("\n", lines.Skip(1).ToArray());
        }
    }
}
