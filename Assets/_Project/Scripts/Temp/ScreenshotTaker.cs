using UnityEngine;
using System.IO;

public class ScreenshotTaker : MonoBehaviour
{
    // Путь для сохранения скриншотов (можно задать в Inspector)
    public string screenshotPath = "";

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
    void Start()
    {
        // Если путь не задан, используем папку проекта (для редактора) или папку приложения (в билде)
        if (string.IsNullOrEmpty(screenshotPath))
        {
            screenshotPath = Application.dataPath + "/Screenshots";
        }

        // Создаём папку, если её нет
        Directory.CreateDirectory(screenshotPath);
    }

    void Update()
    {
        // Проверяем нажатие клавиши K
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeScreenshot();
        }
    }

    void TakeScreenshot()
    {
        // Генерируем уникальное имя файла с временной меткой
        string fileName = "Screenshot_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";
        string fullPath = Path.Combine(screenshotPath, fileName);

        // Делаем скриншот
        ScreenCapture.CaptureScreenshot(fullPath);

        Debug.Log("Скриншот сохранён: " + fullPath);
    }
}