using UnityEngine;

public class GameController : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Score nhận được: " + GameData.score);
    }
}