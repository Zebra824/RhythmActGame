using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuPanel : PanelBase
{
    public Image StartGame;
    public Sprite StartGameOriginal;
    public Sprite StartGameHover;
    
    public Image Exit;
    public Sprite ExitOriginal;
    public Sprite ExitHover;
    
    public Image Setting;
    public Sprite SettingOriginal;
    public Sprite SettingHover;
    
    public GameObject loadingPanel;

    public void OnStartGameButtonHoverEnter()
    {
        StartGame.sprite = StartGameHover;
    }

    public void OnStartGameButtonHoverExit()
    {
        StartGame.sprite = StartGameOriginal;
    }
    
    public void OnExitButtonHoverEnter()
    {
        Exit.sprite = ExitHover;
    }
    
    public void OnExitButtonHoverExit()
    {
        Exit.sprite = ExitOriginal;
    }
    
    public void OnSettingButtonHoverEnter()
    {
        Setting.sprite = SettingHover;
    }
    
    public void OnSettingButtonHoverExit()
    {
        Setting.sprite = SettingOriginal;
    }

    public void EnableLoadingPanel()
    {
        gameObject.SetActive(false);
        loadingPanel.SetActive(true);
    }

    public void ExitApplication()
    {
        Application.Quit();
    }
}
