using UnityEngine;
using UnityEngine.SceneManagement;

public class BAckToMainMEnu : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }
}
