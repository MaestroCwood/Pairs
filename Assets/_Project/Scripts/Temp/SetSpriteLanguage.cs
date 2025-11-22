using UnityEngine;
using UnityEngine.UI;
using YG;

public class SetSpriteLanguage : MonoBehaviour
{

    [SerializeField] Sprite[] images;

    Image imageSet;

    string language;
    private void Awake()
    {
        imageSet = GetComponent<Image>();
    }

    private void Start()
    {
        language = YG2.envir.language;

        if(language == "ru")
            imageSet.sprite = images[0];
    }



}
