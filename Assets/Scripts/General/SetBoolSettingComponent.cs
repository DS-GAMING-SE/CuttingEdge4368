using CuttingEdge.Enemies;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace CuttingEdge
{
    public class SetBoolSettingComponent : MonoBehaviour
    {
        public SettingsManager.BoolSetting targetSetting;
        public UnityEvent<bool> updateSettingOnStart;
        private void Start()
        {
            updateSettingOnStart?.Invoke(SettingsManager.GetBoolSetting(targetSetting));
        }
        public void SetSetting(bool value)
        {
            SettingsManager.SetBoolSetting(value, targetSetting);
        }
    }
}