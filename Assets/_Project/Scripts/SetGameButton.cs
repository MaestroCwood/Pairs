using UnityEngine;
using UnityEngine.SceneManagement;

public class SetGameButton : MonoBehaviour
{
    public enum EButtonType
    {
        NotSet,
        PairNumberBtn,
        PuzzleCategotyBtn
    };

    [SerializeField] public EButtonType buttonType = EButtonType.NotSet;
    [HideInInspector] public GameSettings.EpairNumber PairNumber = GameSettings.EpairNumber.NotSet;
    [HideInInspector] public GameSettings.EpuzzleCategories PuzzleCategores = GameSettings.EpuzzleCategories.NoSet;




    public void SetGameOption(string GameSceneName)
    {
        var comp = gameObject.GetComponent<SetGameButton>();
        switch (comp.buttonType)
        {
            case SetGameButton.EButtonType.PairNumberBtn:
                GameSettings.Instance.SetPairNember(comp.PairNumber);
                break;
            case EButtonType.PuzzleCategotyBtn:
                GameSettings.Instance.SetPuzzleCategories(comp.PuzzleCategores);
                break;
        }

        if (GameSettings.Instance.AllSettingsReady())
        {
            SceneManager.LoadScene(GameSceneName);
        }
    }
}
