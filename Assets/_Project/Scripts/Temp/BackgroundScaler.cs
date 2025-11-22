using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundScaler : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        if (spriteRenderer == null || mainCamera == null)
        {
            Debug.LogError("BackgroundScaler: Missing SpriteRenderer or Main Camera");
            return;
        }

        ScaleBackground();
    }

    void ScaleBackground()
    {
        // Получаем размер камеры в мировых координатах
        float cameraHeight = mainCamera.orthographicSize * 2;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        // Получаем размер спрайта
        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        // Рассчитываем масштаб, чтобы спрайт покрывал всю камеру
        float scaleX = cameraWidth / spriteSize.x;
        float scaleY = cameraHeight / spriteSize.y;

        // Используем больший масштаб, чтобы избежать пустых зон
        float scale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(scale, scale, 1f);
    }
}