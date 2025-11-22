using System;
using UnityEngine;
using YG;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentScore { get; private set; }

    public event EventHandler<int> OnAddScore;


    [SerializeField] int addScoreMin, addScoreMax;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        GameEvents.OnDestroyPairAndAddScore += OnDestroyPairs;

#if !UNITY_EDITOR
        Debug.unityLogger.logEnabled = false;
#endif

    }

    private void Start()
    {
        if(PlayerPrefs.GetInt("Score") > 0)
        {
            currentScore = PlayerPrefs.GetInt("Score");
            OnAddScore?.Invoke(this, currentScore);
           
        }

        Debug.Log(PlayerPrefs.GetInt("Score"));

    }

    private void OnDisable()
    {
        GameEvents.OnDestroyPairAndAddScore -= OnDestroyPairs;
    }

    private void OnDestroyPairs()
    {   
        int rand = Random.Range(addScoreMin, addScoreMax);
        currentScore += rand;
        OnAddScore?.Invoke(this, currentScore);
        SaveScore();
        YG2.SetLeaderboard("Score", currentScore);

    }

    void SaveScore()
    {
        PlayerPrefs.SetInt("Score", currentScore);
        PlayerPrefs.Save();
    }
}
