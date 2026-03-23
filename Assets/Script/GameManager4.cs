using UnityEngine;
using System.IO;

public class GameManager4 : MonoBehaviour
{
    PlayerData data = new PlayerData();
    string path;

    void Start()
    {
        // đường dẫn lưu file
        path = Application.persistentDataPath + "/save.json";

        Debug.Log("Đường dẫn file: " + path);

        // dữ liệu mặc định
        data.playerName = "Sang";
        data.level = 1;
        data.score = 0;
    }

    void Update()
    {
        // SPACE → tăng score
        if (Input.GetKeyDown(KeyCode.Space))
        {
            data.score += 10;
            Debug.Log("Score: " + data.score);
        }

        // S → save file
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveToFile();
        }

        // L → load file
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadFromFile();
        }
    }

    void SaveToFile()
    {
        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(path, json);

        Debug.Log("Đã lưu file:\n" + json);
    }

    void LoadFromFile()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Load thành công: " + data.playerName + " - " + data.score);
        }
        else
        {
            Debug.Log("Chưa có file save");
        }
    }
}