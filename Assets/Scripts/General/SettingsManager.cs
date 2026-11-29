using CuttingEdge.Enemies;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace CuttingEdge
{
    public static class SettingsManager
    {
        public static float sfxVolume = 1f;
        public static float musicVolume = 0.5f;
        public static bool slowMoTutorials = true;
        public static void SetFloatSetting(float value, FloatSetting setting)
        {
            switch (setting)
            {
                case FloatSetting.SFXVolume:
                    sfxVolume = value;
                    break;
                case FloatSetting.MusicVolume:
                    MusicManager.instance.volume = value;
                    break;
            }
        }
        public static void SetBoolSetting(bool value, BoolSetting setting)
        {
            switch (setting)
            {
                case BoolSetting.SlowMoTutorials:
                    slowMoTutorials = value;
                    break;
            }
        }
        public static float GetFloatSetting(FloatSetting setting)
        {
            switch (setting)
            {
                case FloatSetting.SFXVolume:
                    return sfxVolume;
                case FloatSetting.MusicVolume:
                    return musicVolume;
            }
            return -1f;
        }
        public static bool GetBoolSetting(BoolSetting setting)
        {
            switch (setting)
            {
                case BoolSetting.SlowMoTutorials:
                    return slowMoTutorials;
            }
            return false;
        }
        public enum FloatSetting
        {
            SFXVolume,
            MusicVolume
        }
        public enum BoolSetting
        {
            SlowMoTutorials
        }
    }
}
