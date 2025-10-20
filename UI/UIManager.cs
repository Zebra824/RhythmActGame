using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : SingletonBase<UIManager>
{
    private Dictionary<string, string> prefabPathDict = new();
    private Dictionary<string, PanelBase> panelDict = new();
    private Transform m_uiRoot;

    public Transform UIRoot
    {
        get
        {
            if (m_uiRoot == null)
            {
                m_uiRoot = GameObject.Find("Canvas").transform;
            }
            return m_uiRoot;
        }
    }

    private UIManager()
    {
        Init();
    }

    public void OpenPanel(string panelName)
    {
        PanelBase panel = null;
        if (panelDict.TryGetValue(panelName, out panel))
        {
            panel.Open(panelName);
            return;
        }

        string path = "";
        if (!prefabPathDict.TryGetValue(panelName, out path))
        {
            Debug.LogError("此ui没有配置资源路径或名称错误：" + panelName);
            return;
        }

        GameObject panelPrefab = Resources.Load<GameObject>(path);
        GameObject panelObject = GameObject.Instantiate(panelPrefab, m_uiRoot, false);
        panel = panelObject.GetComponent<PanelBase>();
        panelDict.Add(panelName, panel);
    
    }

    public void ClosePanel(string panelName)
    {
        PanelBase panel = null;
        if (!panelDict.TryGetValue(panelName, out panel))
        {
            return;
        }
         
        panel.Close();
    }

    private void Init()
    {
        
    }
}

public class UIPanelName
{
    public const string MainMenu = "MainMenu";
    public const string PlayerHead = "Head";
}
