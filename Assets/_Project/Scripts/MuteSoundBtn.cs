using UnityEngine;
using UnityEngine.UI;

public class MuteSoundBtn : MonoBehaviour
{
    public Sprite UnMutedFxSptire;
    public Sprite MutedFxSprite;

    Button _button;
    SpriteState _state;

    private void Start()
    {
        _button = GetComponent<Button>();
        if(GameSettings.Instance.isSoiundEffectMutedPermanetly())
        {
            _state.pressedSprite = MutedFxSprite;
            _state.highlightedSprite = MutedFxSprite;
            _button.GetComponent<Image>().sprite = MutedFxSprite;
        }
        else
        {
            _state.pressedSprite = UnMutedFxSptire;
            _state.highlightedSprite = UnMutedFxSptire;
            _button.GetComponent<Image>().sprite = UnMutedFxSptire;
        }
    }

    private void OnGUI()
    {
        if(GameSettings.Instance.isSoiundEffectMutedPermanetly() )
        {
            _button.GetComponent<Image>().sprite = MutedFxSprite;
        }
        else
        {
            _button.GetComponent<Image>().sprite = UnMutedFxSptire;
        }
    }

    public void ToggleFxIcon()
    {
        if (GameSettings.Instance.isSoiundEffectMutedPermanetly())
        {
            _state.pressedSprite = UnMutedFxSptire;
            _state.highlightedSprite = UnMutedFxSptire;
            GameSettings.Instance.MuteSoundPermanentlu(false);
        }
        else
        {
            _state.pressedSprite = MutedFxSprite;
            _state.highlightedSprite = MutedFxSprite;
            GameSettings.Instance.MuteSoundPermanentlu(true);
        }
        _button.spriteState = _state;

        GameEvents.OnMuteClick?.Invoke();
    }

}
