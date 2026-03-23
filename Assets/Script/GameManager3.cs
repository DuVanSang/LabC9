using UnityEngine;

public class GameManager3 : MonoBehaviour
{
    PlayerData data = new PlayerData();

    void Start()
    {
        // giả lập dữ liệu ban đầu
        data.playerName = "Sang";
        data.level = 1;
        data.score = 0;

        Debug.Log("Game bắt đầu");
    }

    void Update()
    {
        // SPACE → tăng score
        if (Input.GetKeyDown(KeyCode.Space))
        {
            data.score += 10;
            Debug.Log("Score: " + data.score);
        }

        // L → lưu JSON
        if (Input.GetKeyDown(KeyCode.L))
        {
            SaveData();
        }

        // O → load JSON
        if (Input.GetKeyDown(KeyCode.O))
        {
            LoadData();
        }
    }

    void SaveData()
    {
        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();

        Debug.Log("Đã lưu JSON: " + json);
    }

    void LoadData()
    {
        string json = PlayerPrefs.GetString("PlayerData", "");

        if (json != "")
        {
            data = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log("Load lại: " + data.playerName + " - " + data.score);
        }
        else
        {
            Debug.Log("Chưa có dữ liệu");
        }
    }
}