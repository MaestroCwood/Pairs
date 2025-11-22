
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using YG;

public class PictureManager : MonoBehaviour
{
    public Picture picturePrefab;
    public Transform picturePosition;
    public Vector2 startPosition; // new Vector2(-2.15f, 3.62f);
    [Space]
    [Header("End Game Screen")]
    public GameObject EndGamePanel;
    public GameObject NewBestScoreText;
    public GameObject YourScoreTExt;
    public GameObject EndTimeText;

    public enum GameState
    {
        NoAction,
        MovingOnPositions,
        DeletingPuzzles,
        FlipBack,
        Checking,
        GameEnd
    };

    public enum PuzzleState
    {
        PuzzleRotating,
        CanRotate,
    }

    public enum RevealedState
    {
        NoRevealedm,
        OnRevealed,
        TwoRevealed
    }

    [HideInInspector] public GameState CurrentGameState;
    [HideInInspector] public PuzzleState CurrentPuzzleState;
    [HideInInspector] public RevealedState PuzzleReveleedNumber;

    [HideInInspector]
    public List<Picture> pictureList;

    Vector2 _offset = new Vector2(1.5f, 1.52f);
    Vector2 _offsetFor15Pairs = new Vector2(1.08f, 1.22f);
    Vector2 _offsetFor20Pairs = new Vector2(1.08f, 1.0f);
    Vector3 _newScaleDown = new Vector3(0.9f, 0.9f, 0.001f);

    List<Material> _materialList = new List<Material>();
    List<string> _texturePatchList = new List<string>();
    Material _firstMaterial;
    string _firstTexturePatch;

    int _firstReveledPic;
    int _secondRevealedPic;
    int _reveledPicNumber = 0;
    int _picToDestroy1;
    int _picToDestroy2;

    bool _corutineStarted = false;
    bool isMobileDivece;
    public bool isStartGame { get; private set; } = false;
    int _pairNumbers;
    int _removePairs;
    Timer _gameTimer;

    Camera cam;
    private void Start()
    {
        cam = Camera.main;
        isMobileDivece = YG2.envir.isMobile;
        // расстояние от камеры до плоскости спавна (например, z = 5)
        float distance = 5f;

        // верхний левый угол
        Vector3 topLeft = cam.ViewportToWorldPoint(new Vector3(0.1f, 0.9f, distance));

        // центр экрана
        Vector3 center = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, distance));

        // сохраняем стартовую позицию в угол
        startPosition = new Vector2(topLeft.x, topLeft.y);
        CurrentGameState = GameState.NoAction;
        CurrentPuzzleState = PuzzleState.CanRotate;
        PuzzleReveleedNumber = RevealedState.NoRevealedm;
        _reveledPicNumber = 0;
        _firstReveledPic = -1;
        _secondRevealedPic = -1;

        _removePairs = 0;
        _pairNumbers = (int)GameSettings.Instance.GetPairNumber();
        _gameTimer = GameObject.Find("Main Camera").GetComponent<Timer>();
        LoadMaterials();

        if(GameSettings.Instance.GetPairNumber() == GameSettings.EpairNumber.E10Pairs)
        {
            CurrentGameState = GameState.MovingOnPositions;
            SpawnPictureMesh(4, 5, startPosition, _offset, false);

            // вычисляем центр камеры
            Vector3 center3D = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 5f));
            Vector2 center1 = new Vector2(center3D.x, center3D.y);

            // считаем новую стартовую точку
            Vector2 centeredStart = GetCenteredStartPosition(4, 5, _offset, center1);

            // теперь перемещаем в центрированную сетку
            MovePicture(4, 5, centeredStart, _offset);
        }
        else if (GameSettings.Instance.GetPairNumber() == GameSettings.EpairNumber.E15Pairs)
        {
            CurrentGameState = GameState.MovingOnPositions;
            SpawnPictureMesh(5, 6, startPosition, _offset, false);

            Vector2 centeredStart = GetCenteredStartPosition(5, 6, _offsetFor15Pairs, center);
            MovePicture(5, 6, centeredStart, _offsetFor15Pairs);
        }
        else if (GameSettings.Instance.GetPairNumber() == GameSettings.EpairNumber.E20Pairs)
        {
            CurrentGameState = GameState.MovingOnPositions;
            SpawnPictureMesh(5, 8, startPosition, _offset, true);

            Vector2 centeredStart = GetCenteredStartPosition(5, 8, _offsetFor20Pairs, center);
            MovePicture(5, 8, centeredStart, _offsetFor20Pairs);
        }

    }

    public void ToggleBoolStartGame(bool isGame)
    {
        isStartGame = isGame;
    }
    public void CheckPicture()
    {
        CurrentGameState = GameState.Checking;
        _reveledPicNumber = 0;

        for(int id =0; id< pictureList.Count; id++)
        {
            if(pictureList[id].Revealed && _reveledPicNumber <2)
            {
                if(_reveledPicNumber == 0)
                {
                    _firstReveledPic = id;
                    _reveledPicNumber++;
                }
                else if(_reveledPicNumber == 1)
                {
                    _secondRevealedPic = id;
                    _reveledPicNumber++;
                }
            } 
        }

        if(_reveledPicNumber == 2)
        {
            if (pictureList[_firstReveledPic].GetIndex() == pictureList[_secondRevealedPic].GetIndex() && _firstReveledPic != _secondRevealedPic)
            {
                CurrentGameState = GameState.DeletingPuzzles;
                _picToDestroy1 = _firstReveledPic;
                _picToDestroy2 = _secondRevealedPic;

            }
            else
            {
               CurrentGameState = GameState.FlipBack;
            }

        }

        CurrentPuzzleState = PictureManager.PuzzleState.CanRotate;

        if(CurrentGameState == GameState.Checking)
        {
            CurrentGameState = GameState.NoAction;
        }
    }

    void DestroyPicture()
    {
        if (!isStartGame) return;
        PuzzleReveleedNumber = RevealedState.NoRevealedm;
        
        pictureList[_picToDestroy1].Sesctivate();
        pictureList[_picToDestroy2].Sesctivate();
        _reveledPicNumber = 0;
        _removePairs++;
        CurrentGameState = GameState.NoAction;
        CurrentPuzzleState = PuzzleState.CanRotate;

        GameEvents.OnDestroyPairAndAddScore?.Invoke();
    }

    IEnumerator FlipBack()
    {
        _corutineStarted = true;
        yield return new WaitForSeconds(0.5f); // DELAY FLIP!!!!!
        pictureList[_firstReveledPic].FlipBack();
        pictureList[_secondRevealedPic].FlipBack();

        pictureList[_firstReveledPic].Revealed = false;
        pictureList[_firstReveledPic].Revealed = false;

        PuzzleReveleedNumber = RevealedState.NoRevealedm;
        CurrentGameState = GameState.NoAction;

        _corutineStarted = false;
    }

    void LoadMaterials()
    {
        var materialsFilePatch = GameSettings.Instance.GetMaterialDirectoryName();
        var textureFilePatch = GameSettings.Instance.GetPuzzleCategoryTextureDirctoryName();
        var pairNumber = (int) GameSettings.Instance.GetPairNumber();
        const string matBaseName = "Pic";
        var firstMaterialName = "Back";

        for(var index = 1; index<= pairNumber; index++)
        {
            var currentFilePatch = materialsFilePatch + matBaseName + index;
            Material mat = Resources.Load(currentFilePatch, typeof(Material)) as Material;
            _materialList.Add(mat);

            var currentTextureFilePatch = textureFilePatch + matBaseName + index;
            _texturePatchList.Add(currentTextureFilePatch);
        }

        _firstTexturePatch = textureFilePatch + firstMaterialName;
        _firstMaterial = Resources.Load(materialsFilePatch + firstMaterialName, typeof(Material)) as Material;
    }

    private void Update()
    {   
        if(CurrentGameState == GameState.DeletingPuzzles)
        {
            if( CurrentPuzzleState == PuzzleState.CanRotate)
            {
                DestroyPicture();
                CheckGameEnd();
            }
        }
        if(CurrentGameState == GameState.FlipBack)
        {
            if(CurrentPuzzleState == PuzzleState.CanRotate && !_corutineStarted)
            {
               StartCoroutine( FlipBack());
            }
        }

        if(CurrentGameState == GameState.GameEnd)
        {
            if (pictureList[_firstReveledPic].gameObject.activeSelf == false &&
                pictureList[_secondRevealedPic].gameObject.activeSelf == false &&
                EndGamePanel.activeSelf == false)
            {
                ShowEndGameInFormation();
            }
        }
    }
    bool CheckGameEnd()
    {
        if(_removePairs == _pairNumbers && CurrentGameState != GameState.GameEnd)
        {
            CurrentGameState = GameState.GameEnd;
            _gameTimer.StopTimer();
            Config.PlaceScpreOnBoard(_gameTimer.GetCurrentTime());
        }

        return (CurrentGameState == GameState.GameEnd);
    }

    void ShowEndGameInFormation()
    {
        EndGamePanel.SetActive(true);

        if(Config.IsBestScore() )
        {
            NewBestScoreText.SetActive(true);
            YourScoreTExt.SetActive(false);
        }
        else
        {
            NewBestScoreText.SetActive(false);
            YourScoreTExt.SetActive(true);
        }
        var timer = _gameTimer.GetCurrentTime();
        var minutes = Mathf.Floor(timer / 60);
        var seconds = Mathf.RoundToInt(timer % 60);
        var newText = minutes.ToString("00") + ":" + seconds.ToString("00");
        EndTimeText.GetComponent<TextMeshProUGUI>().text = newText;
    }
    void SpawnPictureMesh(int rows, int columns, Vector2 startPos, Vector2 offset, bool scaleDown)
    {
        pictureList = new List<Picture>();

        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                var tempPicture = Instantiate(picturePrefab, picturePosition.position, picturePrefab.transform.rotation);
                var mnojitelScale = 1.3f;
                if(!isMobileDivece && GameSettings.Instance.GetPairNumber() == GameSettings.EpairNumber.E10Pairs)
                    tempPicture.transform.localScale = new Vector3(transform.localScale.x * mnojitelScale, transform.localScale.y * mnojitelScale);
                if (scaleDown)
                    tempPicture.transform.localScale = _newScaleDown;

                // Старт в углу (вверху экрана)
                tempPicture.transform.position = new Vector3(startPos.x, startPos.y, 0f);

                tempPicture.name = $"Picture_c{col}_r{row}";
                pictureList.Add(tempPicture);
            }
        }

        ApplyTextures();
    }

    Vector2 GetCenteredStartPosition(int rows, int columns, Vector2 offset, Vector2 center)
    {
        // вычисляем ширину и высоту сетки
        float gridWidth = (rows - 1) * offset.x;   // ← row — это движение по X
        float gridHeight = (columns - 1) * offset.y; // ← col — это движение по Y

        // возвращаем точку старта, чтобы сетка была по центру
        return new Vector2(
            center.x - gridWidth / 2f,
            center.y + gridHeight / 2f
        );
    }

    public void ApplyTextures()
    {
        var rndMatIndex = Random.Range(0, _materialList.Count);
        var ApplidTimes = new int[_materialList.Count];

        for(int i = 0; i < _materialList.Count; i++)
        {
            ApplidTimes[i] = 0;
        }

        foreach(var o in pictureList)
        {
            var randPrevious = rndMatIndex;
            var counter = 0;
            var forceMat = false;

            while (ApplidTimes[rndMatIndex] >= 2 || ((randPrevious == rndMatIndex) && !forceMat))
            {
                rndMatIndex = Random.Range(0, _materialList.Count);
                counter++;
                if(counter > 100)
                {
                    for (var j = 0;  j < _materialList.Count; j++)
                    {
                        if (ApplidTimes[j] < 2)
                        {
                            rndMatIndex = j;
                            forceMat = true;
                        }
                    }
                    if (forceMat == false)
                        return;
                }
            }

            o.SetFirstMaterial(_firstMaterial, _firstTexturePatch);
            o.ApplyFirstMaterial();      
            o.SetSecondMaterial(_materialList[rndMatIndex], _texturePatchList[rndMatIndex]);
            o.SetIndex(rndMatIndex);
            o.Revealed = false;
            ApplidTimes[rndMatIndex] += 1;
            forceMat = false;
        }
    }

    void MovePicture(int rows, int columns, Vector2 startPos, Vector2 offset)
    {
        int index = 0;
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                Vector3 targetPosition = new Vector3(
                    startPos.x + (offset.x * row),
                    startPos.y - (offset.y * col),
                    0f
                );
                StartCoroutine(MoveToCenter(pictureList[index].transform, targetPosition));
                index++;
            }
        }
        
    }

    IEnumerator MoveToCenter(Transform obj, Vector3 target)
    {
        float speed = 15f;
        while (Vector3.Distance(obj.position, target) > 0.01f)
        {
            obj.position = Vector3.MoveTowards(obj.position, target, speed * Time.deltaTime);
            yield return null;
        }
        obj.GetComponent<Picture>().FlipDelayToStartPicture();
       
        yield return new WaitForSeconds(3f);
        if (!isStartGame)
        {   
            isStartGame = true;
            obj.GetComponent<Picture>().FlipBack();
            GameEvents.OnGameStart();
        }
           
    }
  
}
