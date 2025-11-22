using System;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static Action OnGameStart;
    public static Action OnMuteClick;
    public static Action<Vector2> OnDestroyPairs;

    public static Action OnDestroyPairAndAddScore;

    public static Action OnRewardedBtnClick;
}
