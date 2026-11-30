using CuttingEdge.Enemies;
using DSGameUtils;
using DSGameUtils.Pools;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CuttingEdge
{
    public static class TutorialManager
    {
        private static GameObject tutorialCanvas;
        private static Image darkTint;
        private static GameObject textBox;
        private static TimeScaleManager.TimeScaleOverride timeScaleOverride;
        private static bool inSlowMo;
        private const float MINIMUM_SLOW_MO_TUTORIAL_DURATION = 1f;
        private static bool shownShieldTutorial = false;
        [RuntimeInitializeOnLoadMethod]
        private static void Initialize()
        {
            EnemyManager.onEnemiesDefeated += (num) => { if (InstanceTracker.Any<EnemyController>()) return; HideTutorialTextBox(); };
            EntityStates.GameStates.Gameplay.onGameStarted += () =>
            { SpawnTutorialTextBox("Click and drag to aim a cut attack. Release to cut all enemies between the two points.", false); };
            EnemyManager.onWaveStarted += (wave) =>
            {
                switch (wave)
                {
                    case 1:
                        SpawnTutorialTextBox("Dodge attacks with WASD.");
                        shownShieldTutorial = false;
                        break;
                    case 5:
                        SpawnTutorialTextBox("Right click to parry incoming projectiles, sending them back towards where you're aiming.");
                        break;
                }
            };
            CutManager.onCut += (result) =>
            {
                if (result == CutManager.CutResults.Blocked)
                {
                    SpawnTutorialTextBox("Shielded enemies block all cutting attacks. Right click to parry a projectile into the shield to break it.", !shownShieldTutorial);
                    shownShieldTutorial = true;
                }
            };
            CuttingEdgeApplication.onUpdate += () =>
            {
                if (inSlowMo && Time.realtimeSinceStartup > MINIMUM_SLOW_MO_TUTORIAL_DURATION + timeScaleOverride.fadeInStartTime &&
                (UnityEngine.Input.GetMouseButtonDown(0) || UnityEngine.Input.GetMouseButtonDown(1)))
                {
                    darkTint.CrossFadeAlpha(0f, 0f, true);
                    TimeScaleManager.RemoveTimeScaleOverride(timeScaleOverride, 0f);
                    inSlowMo = false;
                }
            };
        }
        public static void SpawnTutorialTextBox(string text, bool allowSloMo = true)
        {
            if (!tutorialCanvas) 
            {
                tutorialCanvas = GameObject.Instantiate(Resources.Load<GameObject>("TutorialCanvas"));
                darkTint = tutorialCanvas.transform.GetChild(0).GetComponent<Image>();
                textBox = tutorialCanvas.transform.GetChild(1).gameObject;
            }
            textBox.SetActive(true);
            textBox.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = text;
            if (SettingsManager.slowMoTutorials && EnemyManager.instance.enemiesActive && allowSloMo && !inSlowMo)
            {
                darkTint.CrossFadeAlpha(0.75f, 0.4f, true);
                timeScaleOverride = TimeScaleManager.AddTimeScaleOverride(0.15f, 1f, 0.4f, TimeScaleManager.Priority.Low);
                inSlowMo = true;
            }
            else
            {
                darkTint.CrossFadeAlpha(0f, 0f, true);
            }
        }
        public static void HideTutorialTextBox()
        {
            if (textBox)
            {
                textBox.SetActive(false);
            }
        }
    }
}

