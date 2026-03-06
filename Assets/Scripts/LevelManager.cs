using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour {
    private Coroutine LevelTimer;
    public void StartLevel(bool Short, bool openCharacterSelect = false) {
        // Debug.Log(gameObject.name + " NEW LEVEL ");
        //kill current level stuff
        if (LevelTimer != null) StopCoroutine(LevelTimer);
        if (Globals.ActiveEnemies.Count > 0) {
            foreach (GameObject enemy in Globals.ActiveEnemies) {
                Destroy(enemy);
            }
            Globals.ActiveEnemies.Clear();
        }
        //restart everything
        foreach (EnemySpawner spawner in Globals.EnemySpawners) spawner.SpawnEnemies();
        Globals.GameLengthMinutes = Short ? 10 : 5;
        LevelTimer = StartCoroutine(FadeSliderRoutine());
        Assets.i._PlayerManager.ResetPlayers();

        if (openCharacterSelect) {
            foreach (MenuManager menuManager in Globals.PlayersMenuManagers) {
                menuManager.OpenLevelCharacterSelect();
            }
        }

        Globals.GameState = Globals.eGameState.InGame;
    }

    private IEnumerator FadeSliderRoutine() {
        float duration = Globals.GameLengthMinutes * 60;
        Slider slider = Assets.i.UILevelTimerSlider;
        float startValue = 1f;
        float endValue = 0.1f;
        float stepSize = 0.025f;

        int steps = Mathf.CeilToInt((startValue - endValue) / stepSize);
        float waitTime = duration / steps;

        for (int i = 0; i <= steps; i++) {
            float newValue = Mathf.Max(startValue - (i * stepSize), endValue);
            slider.value = newValue;
            if (newValue < 0.25f) {
                slider.fillRect = Assets.i.UIRedBarFill;
                Assets.i.UIGreenBarFill.gameObject.SetActive(false);
                Assets.i.UIRedBarFill.gameObject.SetActive(true);
            }
            else {
                Assets.i.UIGreenBarFill.gameObject.SetActive(true);
                Assets.i.UIRedBarFill.gameObject.SetActive(false);
                slider.fillRect = Assets.i.UIGreenBarFill;
            }
            yield return new WaitForSeconds(waitTime);
        }
        slider.value = endValue;
        foreach (MenuManager MM in Globals.PlayersMenuManagers) MM.OpenResultsMenu();
    }
}
