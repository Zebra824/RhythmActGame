using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChooseLevelPanel : PanelBase
{
   public TMP_Dropdown dropdown;
   private bool _isDirty;

   private void Awake()
   {
      dropdown.onValueChanged.AddListener(OnValueChanged);
      dropdown.captionText.text = "Choose Level";
      dropdown.RefreshShownValue();
   }

   private void Update()
   {
      if (!_isDirty)
      {
         dropdown.captionText.text = "Choose Level";
      }
   }

   private void OnValueChanged(int value)
   {
      EventManager.Instance.Invoke(EventType.UIChooseLevel, value);
      _isDirty = true;
   }
}
