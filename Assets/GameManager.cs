using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlatformController platformController;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ResetPlatform()
    {
        if (platformController != null)
        {
            platformController.ResetTilt();
        }
    }

    public void WinGame()
    {
        Debug.Log("You Win!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}