using CuttingEdge.Enemies;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace CuttingEdge
{
    public class SetFloatSettingComponent : MonoBehaviour
    {
        public SettingsManager.FloatSetting targetSetting;
        public UnityEvent<float> updateSettingOnStart;
        private void Start()
        {
            updateSettingOnStart?.Invoke(SettingsManager.GetFloatSetting(targetSetting));
        }
        public void SetSetting(float value)
        {
            SettingsManager.SetFloatSetting(value, targetSetting);
        }
    }
}