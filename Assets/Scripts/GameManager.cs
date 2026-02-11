using UnityEngine;
using UnityEngine.Windows;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float globalVolume;
    public float musicVolume;
    public float SFXlVolume;

    private void Awake()
    {
        // Simple Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        // Add your game over logic here (restart, menu, etc.)
    }

    public void overrideGlobalVol(float input)
    {
        globalVolume = input;
    }
    public void overrideMusicVol(float input)
    {

        musicVolume = input;
    }
    public void overrideSFXVol(float input)
    {

        SFXlVolume = input;
    }
}
