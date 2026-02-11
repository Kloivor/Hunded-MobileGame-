using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Play : MonoBehaviour
{
    public Slider GlobalVol;
    public Slider MusicVol;
    public Slider SFXVol;

    private void Start()
    {
        GlobalVol.value = GameManager.Instance.globalVolume;
        MusicVol.value = GameManager.Instance.musicVolume;
        SFXVol.value = GameManager.Instance.SFXlVolume;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void Update()
    {
        Debug.Log(GlobalVol.value + "         " + MusicVol.value + "         " + SFXVol.value);
        if (GameManager.Instance.globalVolume != GlobalVol.value) GameManager.Instance.overrideGlobalVol(GlobalVol.value);
        if (GameManager.Instance.musicVolume != MusicVol.value) GameManager.Instance.overrideMusicVol(MusicVol.value);
        if (GameManager.Instance.SFXlVolume != SFXVol.value) GameManager.Instance.overrideSFXVol(SFXVol.value);
    }
}
