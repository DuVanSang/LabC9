using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        GameData.score = 100; // truyền dữ liệu
        SceneManager.LoadScene("Game");
    }
}