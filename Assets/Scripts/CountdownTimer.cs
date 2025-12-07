using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Remove this line if you won't use TextMeshPro

public class CountdownTimer : MonoBehaviour
{
    [Header("Start Time (set in Inspector)")]
    [Tooltip("Whole minutes to start from.")]
    public int startMinutes = 2;
    [Tooltip("Extra seconds to add on top of minutes.")]
    [Range(0, 59)] public int startSeconds = 0;

    [Header("Options")]
    [Tooltip("Start counting down automatically on Enable/Play.")]
    public bool autoStart = true;
    [Tooltip("If true, uses unscaled time (ignores Time.timeScale).")]
    public bool useUnscaledTime = false;

    [Header("UI (optional)")]
    [Tooltip("TextMeshProUGUI that displays the timer. Leave empty if you don't want on-screen text.")]
    public TextMeshProUGUI timerText;

    private float _timeRemaining;        // seconds
    private bool _isRunning = false;
    private bool _firedTimeUp = false;

    void OnEnable()
    {
        ResetTimer();
        if (autoStart) StartTimer();
    }

    void Update()
    {
        if (!_isRunning || _firedTimeUp) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        _timeRemaining -= dt;

        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            _isRunning = false;
            UpdateUI();
            TimeUp();
            return;
        }

        UpdateUI();
    }

    // --- Public controls (if you want to start/stop from other scripts/buttons) ---
    public void StartTimer() { _isRunning = true; }
    public void StopTimer() { _isRunning = false; }
    public void ResetTimer()
    {
        _firedTimeUp = false;
        _timeRemaining = Mathf.Max(0f, startMinutes * 60f + startSeconds);
        UpdateUI();
    }
    public void SetTime(int minutes, int seconds)
    {
        startMinutes = Mathf.Max(0, minutes);
        startSeconds = Mathf.Clamp(seconds, 0, 59);
        ResetTimer();
    }

    // --- Internals ---
    private void UpdateUI()
    {
        if (timerText == null) return;

        int total = Mathf.CeilToInt(_timeRemaining);
        int minutes = total / 60;
        int seconds = total % 60;
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void TimeUp()
    {
        if (_firedTimeUp) return;
        _firedTimeUp = true;

        // If you have a LevelManager with RestartLevel(), use it. Otherwise reload current scene.
        try
        {
            // Optional: if your project has LevelManager singleton like earlier
            var levelManagerType = System.Type.GetType("LevelManager");
            if (levelManagerType != null)
            {
                var prop = levelManagerType.GetProperty("Instance");
                var instance = prop?.GetValue(null, null);
                var method = levelManagerType.GetMethod("RestartLevel");
                if (instance != null && method != null)
                {
                    method.Invoke(instance, null);
                    return;
                }
            }
        }
        catch { /* fall back to SceneManager */ }

        // Fallback: reload the current scene
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
