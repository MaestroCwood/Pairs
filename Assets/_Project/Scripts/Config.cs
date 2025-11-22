using UnityEngine;
using System.Text.RegularExpressions;
using System.IO;

public class Config
{
#if UNITY_EDITOR
    static readonly string Dir = Directory.GetCurrentDirectory();
#elif UNITY_ANDROID
    static readonly string Dir = Application.persistentDataPath;
#else
    static readonly string Dir = Directory.GetCurrentDirectory();
#endif

    static readonly string File = @"\PairMatching.ini";
    static readonly string Patch = Dir + File;

    const int NumberOfScoreRecords = 3;

    public static float[] ScoreTimeList10Pairs = new float[NumberOfScoreRecords];
    public static string[] PairNumberList10Pairs = new string[NumberOfScoreRecords];

    public static float[] ScoreTimeList15Pairs = new float[NumberOfScoreRecords];
    public static string[] PairNumberList15Pairs = new string[NumberOfScoreRecords];

    public static float[] ScoreTimeList20Pairs = new float[NumberOfScoreRecords];
    public static string[] PairNumberList20Pairs = new string[NumberOfScoreRecords];

    static bool _bestScore = false;

    public static void CreateSCoreFile()
    {
#if UNITY_WEBGL
        LoadFromPlayerPrefs();
#else
        if (!File.Exists(Patch))
            CreateFile();

        UpdateScoreList();
#endif
    }

    public static void UpdateScoreList()
    {
#if UNITY_WEBGL
        LoadFromPlayerPrefs();
#else
        using (var file = new StreamReader(Patch))
        {
            UpdateScoreList(file, ScoreTimeList10Pairs, PairNumberList10Pairs);
            UpdateScoreList(file, ScoreTimeList15Pairs, PairNumberList15Pairs);
            UpdateScoreList(file, ScoreTimeList20Pairs, PairNumberList20Pairs);
        }
#endif
    }

    static void UpdateScoreList(StreamReader file, float[] scoreTimeList, string[] pairNumberList)
    {
        if (file == null) return;

        var line = file.ReadLine();
        while (line != null && line[0] == '(')
            line = file.ReadLine();

        for (int i = 1; i <= NumberOfScoreRecords; i++)
        {
            if (line == null) break;

            var word = line.Split('#');
            if (word.Length < 2)
            {
                line = file.ReadLine();
                continue;
            }

            if (word[0] == i.ToString())
            {
                string[] substrings = Regex.Split(word[1], "D");
                if (float.TryParse(substrings[0], out var scoreOnPosition))
                {
                    scoreTimeList[i - 1] = scoreOnPosition;
                    if (scoreTimeList[i - 1] > 0)
                    {
                        var dataTime = Regex.Split(substrings[1], "T");
                        pairNumberList[i - 1] = dataTime[0] + "T" + dataTime[1];
                    }
                    else
                    {
                        pairNumberList[i - 1] = " ";
                    }
                }
                else
                {
                    scoreTimeList[i - 1] = 0;
                    pairNumberList[i - 1] = " ";
                }
            }
            line = file.ReadLine();
        }
    }

    public static void PlaceScpreOnBoard(float time)
    {
        UpdateScoreList();
        _bestScore = false;

        switch (GameSettings.Instance.GetPairNumber())
        {
            case GameSettings.EpairNumber.E10Pairs:
                PlaceScoreOnBoard(time, ScoreTimeList10Pairs, PairNumberList10Pairs);
                break;
            case GameSettings.EpairNumber.E15Pairs:
                PlaceScoreOnBoard(time, ScoreTimeList15Pairs, PairNumberList15Pairs);
                break;
            case GameSettings.EpairNumber.E20Pairs:
                PlaceScoreOnBoard(time, ScoreTimeList20Pairs, PairNumberList20Pairs);
                break;
        }

        SaveSCoreList();
    }

    static void PlaceScoreOnBoard(float time, float[] scoreTimeList, string[] pairNumberList)
    {
        var theTime = System.DateTime.Now.ToString("HH:mm");
        var theData = System.DateTime.Now.ToString("dd/MM/yyyy");
        var currentDate = theData + "T" + theTime;

        for (int i = 0; i < NumberOfScoreRecords; i++)
        {
            if (scoreTimeList[i] > time || scoreTimeList[i] == 0.0f)
            {
                if (i == 0)
                    _bestScore = true;

                for (var moveDownFrom = (NumberOfScoreRecords - 1); moveDownFrom > i; moveDownFrom--)
                {
                    scoreTimeList[moveDownFrom] = scoreTimeList[moveDownFrom - 1];
                    pairNumberList[moveDownFrom] = pairNumberList[moveDownFrom - 1];
                }

                scoreTimeList[i] = time;
                pairNumberList[i] = currentDate;
                break;
            }
        }
    }

    public static bool IsBestScore() => _bestScore;

    public static void CreateFile() => SaveSCoreList();

    public static void SaveSCoreList()
    {
#if UNITY_WEBGL
        SaveToPlayerPrefs();
#else
        File.WriteAllText(Patch, string.Empty);
        using (var writer = new StreamWriter(Patch, false))
        {
            writer.WriteLine("(10PAIRS)");
            WriteScoreList(writer, ScoreTimeList10Pairs, PairNumberList10Pairs);

            writer.WriteLine("(15PAIRS)");
            WriteScoreList(writer, ScoreTimeList15Pairs, PairNumberList15Pairs);

            writer.WriteLine("(20PAIRS)");
            WriteScoreList(writer, ScoreTimeList20Pairs, PairNumberList20Pairs);
        }
#endif
    }

    static void WriteScoreList(StreamWriter writer, float[] timeList, string[] dateList)
    {
        for (int i = 1; i <= NumberOfScoreRecords; i++)
        {
            var x = timeList[i - 1].ToString();
            writer.WriteLine(i.ToString() + "#" + x + "D" + dateList[i - 1]);
        }
    }

    // ------------------- WEBGL PlayerPrefs backup ---------------------

    static void SaveToPlayerPrefs()
    {
        SaveArray("10Pairs", ScoreTimeList10Pairs, PairNumberList10Pairs);
        SaveArray("15Pairs", ScoreTimeList15Pairs, PairNumberList15Pairs);
        SaveArray("20Pairs", ScoreTimeList20Pairs, PairNumberList20Pairs);

        PlayerPrefs.Save();
    }

    static void SaveArray(string prefix, float[] scores, string[] dates)
    {
        for (int i = 0; i < NumberOfScoreRecords; i++)
        {
            PlayerPrefs.SetFloat($"{prefix}_Score_{i}", scores[i]);
            PlayerPrefs.SetString($"{prefix}_Date_{i}", dates[i]);
        }
    }

    static void LoadFromPlayerPrefs()
    {
        LoadArray("10Pairs", ScoreTimeList10Pairs, PairNumberList10Pairs);
        LoadArray("15Pairs", ScoreTimeList15Pairs, PairNumberList15Pairs);
        LoadArray("20Pairs", ScoreTimeList20Pairs, PairNumberList20Pairs);
    }

    static void LoadArray(string prefix, float[] scores, string[] dates)
    {
        for (int i = 0; i < NumberOfScoreRecords; i++)
        {
            scores[i] = PlayerPrefs.GetFloat($"{prefix}_Score_{i}", 0f);
            dates[i] = PlayerPrefs.GetString($"{prefix}_Date_{i}", " ");
        }
    }
}
