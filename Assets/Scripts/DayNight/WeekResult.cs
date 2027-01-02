using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(TimeManager))]
public class WeekResult : MonoBehaviour
{
    [SerializeField] private Needs playerNeeds;
    private TimeManager clock;
    private DayTransition screen;
    private bool offeredEarlyFinish;

    private void OnEnable()
    {
        clock = GetComponent<TimeManager>();
        clock.OnWeekFinished += FinishWeek;
        if (playerNeeds) playerNeeds.OnNeedsChanged += CheckNeedsAndProgress;
    }

    private void Start()
    {
        screen = new DayTransition(transform);
        screen.ShowIntroduction(ContinuePlaying);
        PauseForScreen();
    }

    private void OnDisable()
    {
        clock.OnWeekFinished -= FinishWeek;
        if (playerNeeds) playerNeeds.OnNeedsChanged -= CheckNeedsAndProgress;
        if (screen != null) CloseScreen();
    }

    private void CheckNeedsAndProgress()
    {
        if (clock.IsGameOver) return;

        string depletedNeed = GetDepletedNeed();
        // An empty need takes priority even if the player has reached the study goal.
        if (depletedNeed != null)
        {
            ShowResult(false, depletedNeed);
        }
        else if (playerNeeds.IsPreparedForExam && !offeredEarlyFinish &&
            !(clock.IsChangingDay && clock.day >= TimeManager.LastDay))
        {
            // Offer an early finish only once, even if the player chooses to keep playing.
            offeredEarlyFinish = true;
            screen = new DayTransition(transform);
            screen.ShowStudyGoalReached(FinishWeek, ContinuePlaying);
            PauseForScreen();
        }
    }

    private string GetDepletedNeed()
    {
        if (playerNeeds.hunger <= 0) return "La barra de hambre";
        if (playerNeeds.energy <= 0) return "La barra de energía";
        if (playerNeeds.hygiene <= 0) return "La barra de higiene";
        if (playerNeeds.social <= 0) return "La barra social";
        return null;
    }

    private void FinishWeek()
    {
        string depletedNeed = GetDepletedNeed();
        ShowResult(depletedNeed == null && playerNeeds.IsPreparedForExam, depletedNeed);
    }

    private void ShowResult(bool passed, string depletedNeed)
    {
        clock.EndGame();
        screen?.Close();
        screen = new DayTransition(transform);
        screen.ShowResult(passed, playerNeeds.study, depletedNeed, Restart);
        PauseForScreen();
    }

    private static void PauseForScreen()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ContinuePlaying()
    {
        CloseScreen();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Restore time and audio before resuming play or reloading the scene.
    private void CloseScreen()
    {
        screen.Close();
        screen = null;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void Restart()
    {
        CloseScreen();
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
