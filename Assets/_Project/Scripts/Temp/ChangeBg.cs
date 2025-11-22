using UnityEngine;
using UnityEngine.UI;

public class ChangeBg : MonoBehaviour
{
    public Sprite[] bgSprite;
    public SpriteRenderer bgImage;
    int currentIndex;


    private void Start()
    {
        UpdateBackground();
    }

    public void NextBgSprite()
    {
        if (bgSprite.Length == 0) return;
        currentIndex = (currentIndex + 1) % bgSprite.Length;
        UpdateBackground();
    }

    public void PrevBgSprite()
    {
        if (bgSprite.Length == 0) return;
        currentIndex = (currentIndex - 1 + bgSprite.Length) % bgSprite.Length;
        UpdateBackground();
    }

    private void UpdateBackground()
    {
        bgImage.sprite = bgSprite[currentIndex];
    }

}
