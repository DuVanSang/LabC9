using UnityEngine;

public class Player : MonoBehaviour
{
    public GameConfig config;

    void Start()
    {
        Debug.Log("Speed: " + config.playerSpeed);
        Debug.Log("HP: " + config.playerHP);
        Debug.Log("Damage: " + config.playerDamage);
    }
}