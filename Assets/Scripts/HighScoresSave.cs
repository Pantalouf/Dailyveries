using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class HighScoresSave
{
    [System.Serializable]
    private class SaveData
    {
        public List<int> scores = new List<int>();
    }

    private const int maxScores = 5;
    private static string filePath => Path.Combine(Application.persistentDataPath, "highscores.json");

    //Ajoute un score et renvoie le top 5 à jour
    public static List<int> AddScore(int score)
    {
        SaveData data = Load();

            data.scores.Add(score);
            data.scores.Sort((a, b) => b.CompareTo(a));
            if (data.scores.Count > maxScores) 
                data.scores.RemoveAt(maxScores);
            File.WriteAllText(filePath, JsonUtility.ToJson(data, true));

        return data.scores;
    }

    private static SaveData Load()
    {
        if (!File.Exists(filePath)) return new SaveData();
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(filePath));
    }
}
