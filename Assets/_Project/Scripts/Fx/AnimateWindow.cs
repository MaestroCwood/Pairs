using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class AnimateWindow : MonoBehaviour
{
    [SerializeField] GameObject windowObject;
    [SerializeField] float speed = 0.1f;
    [SerializeField] float duration;

    [SerializeField] AudioClip closedFx;
    [SerializeField] AudioClip openFx;

    [SerializeField] LeanTweenType type;

    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }


    public void HideWindow()
    {   
        audioSource.clip = closedFx;
        audioSource.Play();
        windowObject.transform.LeanScale(Vector3.one * 1.2f, speed).setEase(type).setOnComplete(() =>
        {
            windowObject.LeanScale(Vector3.zero, duration).setEase(type).setOnComplete(() =>
            {
                windowObject.gameObject.SetActive(false);
            });
        });
    }

    public void ShowWindow()
    {
        windowObject.SetActive(true);
        audioSource.clip = openFx;
        audioSource.Play();
        windowObject.transform.localScale = Vector3.zero;
        
        windowObject.transform.LeanScale(Vector3.one * 1.2f, speed).setEase(type).setOnComplete(() =>
        {
            windowObject.transform.LeanScale(Vector3.one, duration).setEase(type);
        });
    }
}
