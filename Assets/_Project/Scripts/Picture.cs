using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Picture : MonoBehaviour
{
    public AudioClip PressSound;

    Material _firstMaterial;
    Material _secondMaterial;

    Quaternion _currentRotation;

    [HideInInspector] public bool Revealed = false;
    PictureManager _pictureManager;

    bool _cliccked = false;
   
    int _index;

    AudioSource audioSource;

    public void SetIndex(int id) { _index = id; }
    public int GetIndex() {  return _index; }

    private void Start()
    {
        Revealed = false;
        _cliccked = false;
        _pictureManager = GameObject.Find("[PictureManager]").GetComponent<PictureManager>();
        _currentRotation = gameObject.transform.rotation;

        audioSource = GetComponent<AudioSource>();
        audioSource.clip = PressSound;

        // StartCoroutine(LoopRotation(45, true));

        GameEvents.OnRewardedBtnClick += OnRewardedClick;

        
    }


    private void OnMouseDown()
    {
        if (_cliccked == false && _pictureManager.isStartGame && _pictureManager.CurrentPuzzleState == PictureManager.PuzzleState.CanRotate)
        {
            _pictureManager.CurrentPuzzleState = PictureManager.PuzzleState.PuzzleRotating;

            if (!GameSettings.Instance.isSoiundEffectMutedPermanetly())
            {
                audioSource.pitch = 1.1f;
                audioSource.volume = 0.5f;
                audioSource.Play();
            }

            _cliccked = true;

           
            StartCoroutine(LoopRotation(45, false));
        }
    }

    public void FlipBack()
    {
        if(gameObject.activeSelf && _pictureManager.isStartGame)
        {
            _pictureManager.CurrentPuzzleState = PictureManager.PuzzleState.PuzzleRotating;
            Revealed = false;
            if (GameSettings.Instance.isSoiundEffectMutedPermanetly() == false)
            {
                audioSource.pitch = 0.8f;
                audioSource.volume = 0.1f;
                audioSource.Play();
            }        
               
            
            StartCoroutine(LoopRotation(45, true));
        }
    }

    IEnumerator DelayToStartFxShowPicture()
    {
        StartCoroutine(LoopRotation(45, false));
        yield return new WaitForSeconds(3f);
       // StartCoroutine(LoopRotation(45, false));
       
        FlipBack();

    }

    public void FlipDelayToStartPicture()
    {   
        StartCoroutine(DelayToStartFxShowPicture());
    }

    IEnumerator flipOnRewarded()
    {
        StartCoroutine(LoopRotation(45, false));
       
        yield return new WaitForSeconds(5f);
       _pictureManager.ToggleBoolStartGame(true);
        FlipBack();
    }

    IEnumerator LoopRotation(float angle, bool firstMat)
    {   
      
        var rot = 0f;
        const float dir = 1f;
        const float rotSpeed = 180f;
        const float rotSpeed1 = 90f;
        var startAngle = angle;
        var assigned = false;

        if (firstMat)
        {
            while(rot< angle)
            {
                var step = Time.deltaTime * rotSpeed1;
                gameObject.GetComponent<Transform>().Rotate(new Vector3(0, 2, 0) * step * dir);
                if(rot>-(startAngle -2) && assigned == false)
                {
                    ApplyFirstMaterial();
                    assigned = true;
                }

                rot += (1 * step * dir);
                yield return null;
            }
        }
        else
        {
            while(angle >0)
            {
                float step = Time.deltaTime * rotSpeed;
                gameObject.GetComponent<Transform>().Rotate(new Vector3(0,2,0) * step * dir);
                angle -= (1 * step * dir);
                yield return null;
            }
        }

        gameObject.GetComponent<Transform>().rotation = _currentRotation;

        if(!firstMat )
        {   
            Revealed = true;
            ApplySecondMaterial();
            _pictureManager.CheckPicture();
        }
        else
        {
            _pictureManager.PuzzleReveleedNumber = PictureManager.RevealedState.NoRevealedm;
            _pictureManager.CurrentPuzzleState = PictureManager.PuzzleState.CanRotate;
        }

        _cliccked = false;
    }

    public void SetFirstMaterial( Material material, string texturePatch )
    {
        _firstMaterial = material;
        _firstMaterial.mainTexture = Resources.Load(texturePatch, typeof(Texture2D)) as Texture2D;
    }

    public void SetSecondMaterial(Material material, string texturePatch)
    {
        _secondMaterial = material;
        _secondMaterial.mainTexture = Resources.Load(texturePatch, typeof(Texture2D)) as Texture2D;
    }

    public void ApplyFirstMaterial()
    {
        gameObject.GetComponent<Renderer>().material = _firstMaterial;
    }

    public void ApplySecondMaterial()
    {
        gameObject.GetComponent<Renderer>().material = _secondMaterial;
    }

    public void Sesctivate()
    {
        StartCoroutine(DeactivateCorutine());
    }

    IEnumerator DeactivateCorutine()
    {
        Revealed = false;
        yield return new WaitForSeconds(1f); // DELAY TO DESTROY!!!!
        gameObject.SetActive(false );

    }

    private void OnDisable()
    {
        GameEvents.OnRewardedBtnClick -= OnRewardedClick;
        GameEvents.OnDestroyPairs?.Invoke(transform.position);
    }

    private void OnRewardedClick()
    {
        StartCoroutine(flipOnRewarded());
        Debug.Log("ONREWRDEDCLIK!");
    }
}
