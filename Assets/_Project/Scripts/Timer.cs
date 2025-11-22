using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [Header("UI Settings")]
    public GUIStyle clockStyle;

    [Tooltip("Позиция таймера на экране (в пикселях от левого нижнего угла)")]
    public Vector2 screenPosition = new Vector2(20, 20);

    [Tooltip("Размер области таймера")]
    public Vector2 size = new Vector2(120, 50);

    [Tooltip("Выравнивание позиции (Relative to Screen)")]
    public TextAnchor anchor = TextAnchor.UpperLeft;


    [SerializeField] TextMeshProUGUI timerText;

    float _timer;
    bool _stopTimer = true;

    private void Awake()
    {
        GameEvents.OnGameStart += OnGameStart;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStart -= OnGameStart;
    }

    private void OnGameStart()
    {
        _stopTimer = false;
        _timer = 0f;

        Debug.Log("ONGameStart!!!");
    }

    private void Update()
    {
        if (!_stopTimer)
        {
            _timer += Time.deltaTime;
            SetTxtTimer();
        }
            
    }

    void SetTxtTimer()
    {
        float minutes = Mathf.Floor(_timer / 60);
        float seconds = Mathf.RoundToInt(_timer % 60);
        string timeText = $"{minutes:00}:{seconds:00}";
        timerText.text = timeText;
    }

    private void OnGUI()
    {
        // вычисляем минуты и секунды
        float minutes = Mathf.Floor(_timer / 60);
        float seconds = Mathf.RoundToInt(_timer % 60);
        string timeText = $"{minutes:00}:{seconds:00}";

        // позиция и размер
      //  Rect rect = GetAnchoredRect(screenPosition, size, anchor);

        // рисуем без растяжения
     //   GUI.Label(rect, timeText, clockStyle);
    }

    public float GetCurrentTime() => _timer;

    public void StopTimer() => _stopTimer = true;

    // 🔧 вспомогательный метод для выравнивания
    private Rect GetAnchoredRect(Vector2 pos, Vector2 size, TextAnchor anchor)
    {
        float x = pos.x;
        float y = pos.y;

        switch (anchor)
        {
            case TextAnchor.UpperLeft:
                y = pos.y;
                break;
            case TextAnchor.UpperRight:
                x = Screen.width - pos.x - size.x;
                y = pos.y;
                break;
            case TextAnchor.LowerLeft:
                y = Screen.height - pos.y - size.y;
                break;
            case TextAnchor.LowerRight:
                x = Screen.width - pos.x - size.x;
                y = Screen.height - pos.y - size.y;
                break;
            case TextAnchor.MiddleCenter:
                x = (Screen.width - size.x) / 2f + pos.x;
                y = (Screen.height - size.y) / 2f + pos.y;
                break;
        }

        return new Rect(x, y, size.x, size.y);
    }
}
