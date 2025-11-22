using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{   
    readonly Dictionary<EpuzzleCategories, string> _puzzleCatDirectory = new Dictionary<EpuzzleCategories, string>();
    int settings;
    const int SettingsNumber = 2;
    bool _muteFxPermanently = false;

    public enum EpairNumber
    {
        NotSet = 0,
        E10Pairs = 10,
        E15Pairs = 15,
        E20Pairs = 20,
    }

    public enum EpuzzleCategories
    {
        NoSet,
        Fruits,
        Vegetbles
    }

    public struct Settings
    {
        public EpairNumber PairsNumber;
        public EpuzzleCategories PuzzleCategory;
    };

    private Settings _gameSettings;

    public static GameSettings Instance;


    private void Awake()
    {
        if(Instance == null)
        {
            DontDestroyOnLoad(this);
            Instance = this;
        } else
        {
            Destroy(this);
        }
           
    }


    private void Start()
    {
        SetPuzzleCatDirectory();
        _gameSettings = new Settings();
        ResetGameSettings();
    }

    void SetPuzzleCatDirectory()
    {
        _puzzleCatDirectory.Add(EpuzzleCategories.Fruits, "Fruits");
        _puzzleCatDirectory.Add(EpuzzleCategories.Vegetbles, "Vegetables");
    }

    public void SetPairNember(EpairNumber Number)
    {
        if (_gameSettings.PairsNumber == EpairNumber.NotSet)
            settings++;
        _gameSettings.PairsNumber = Number;
    }

    public void SetPuzzleCategories(EpuzzleCategories cat)
    {
        if(_gameSettings.PuzzleCategory == EpuzzleCategories.NoSet)
            settings++;
        _gameSettings.PuzzleCategory = cat;
    }

    public EpairNumber GetPairNumber() 
    {
        return _gameSettings.PairsNumber;
    }

    public EpuzzleCategories GetPuzzleCategiry()
    {
        return _gameSettings.PuzzleCategory;
    }

    public void ResetGameSettings()
    {
        settings = 0;
        _gameSettings.PuzzleCategory = EpuzzleCategories.NoSet;
        _gameSettings.PairsNumber = EpairNumber.NotSet;
    }

    public bool AllSettingsReady()
    {
        return settings == SettingsNumber;
    }

    public string GetMaterialDirectoryName()
    {
        return "Materials/";
    }

    public string GetPuzzleCategoryTextureDirctoryName()
    {
        if(_puzzleCatDirectory.ContainsKey(_gameSettings.PuzzleCategory))
        {
            return "Graphics/PuzzleCat/" + _puzzleCatDirectory[_gameSettings.PuzzleCategory] + "/";
        } else
        {
            Debug.LogError("ERROR: CANNOT GET DIRECOTRY");
            return "";
        }
    }

    public void MuteSoundPermanentlu(bool muted)
    {
        _muteFxPermanently = muted;
    } 

    public bool isSoiundEffectMutedPermanetly()
    {
        return _muteFxPermanently;
    }
}
