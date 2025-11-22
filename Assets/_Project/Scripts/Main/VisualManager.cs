using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class VisualManager : MonoBehaviour
{
    [SerializeField] GameObject partfxDetroy;
    [SerializeField] TextMeshProUGUI scoreTxt;


    private bool isQuitting;
    private void Awake()
    {
        GameEvents.OnDestroyPairs += OnDestroyParis;
        Application.quitting += () => isQuitting = true;

        GameManager.Instance.OnAddScore += GameManagerAddScore;
    }

    private void OnDisable()
    {
        GameEvents.OnDestroyPairs -= OnDestroyParis;
        GameManager.Instance.OnAddScore -= GameManagerAddScore;
    }

   

    private void OnDestroy()
    {
        GameEvents.OnDestroyPairs -= OnDestroyParis;
    }
    private void OnDestroyParis(Vector2 pos)
    {
        if (!Application.isPlaying) return;
        if (isQuitting) return;
        if (gameObject.scene.isLoaded == false) return;
        Instantiate(partfxDetroy, pos, Quaternion.identity) ;
    }


    public void UpdateScoreTxtUI(int score)
    {
        scoreTxt.text = score.ToString();
    }

    private void GameManagerAddScore(object sender, int e)
    {
        //  UpdateScoreTxtUI(e);
        StartCoroutine(AddTimerScoreDelay(e));
        StartCoroutine(AudioDelay());
      
    }

    IEnumerator AudioDelay()
    {
        for (int i = 0; i < 10; i++)
        {
            AudioManager.instance.PlaySfx(2);
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator AddTimerScoreDelay(int scoreToAdd)
    {
        int startScore = GameManager.Instance.currentScore;
        int targetScore = startScore + scoreToAdd;
        float elapsed = 0f;
        float duration = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration; // от 0 до 1
            int currentScore = Mathf.RoundToInt(Mathf.Lerp(startScore, targetScore, t));
            UpdateScoreTxtUI(currentScore);
         
            yield return null;
        }

        UpdateScoreTxtUI(targetScore);
    }
}
