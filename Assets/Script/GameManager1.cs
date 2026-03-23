using UnityEngine;

public class GameManager1 : MonoBehaviour
{
    public int score = 0;
    public int highScore = 0;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("HighScore cũ: " + highScore);
    }

    void Update()
    {
        // SPACE → tăng điểm
        if (Input.GetKeyDown(KeyCode.Space))
        {
            score += 10;
            Debug.Log("Score hiện tại: " + score);
        }

        // S → lưu
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveHighScore();
        }

        // R → reset score hiện tại
        if (Input.GetKeyDown(KeyCode.R))
        {
            score = 0;
            Debug.Log("Đã reset score về 0");
        }

        // D → xoá HighScore
        if (Input.GetKeyDown(KeyCode.D))
        {
            PlayerPrefs.DeleteKey("HighScore");
            highScore = 0;
            Debug.Log("Đã xoá HighScore");
        }
    }

    void SaveHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            Debug.Log("Đã lưu HighScore mới: " + highScore);
        }
        else
        {
            Debug.Log("Không cần lưu (score chưa cao hơn)");
        }
    }
}