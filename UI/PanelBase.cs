using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PanelBase : MonoBehaviour
{
    protected string panelName;
    protected bool isOpened = false;

    public void Open(string name)
    {
        if (isOpened)
        {
            return;
        }

        if (panelName == null)
        {
            panelName = name;
        }

        gameObject.SetActive(true);
        isOpened = true;
    }

    public void Close()
    {
        if (!isOpened)
        {
            return;
        }
        gameObject.SetActive(false);
        isOpened = false;
    }
}
