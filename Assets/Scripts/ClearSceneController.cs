using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneController : MonoBehaviour
{
    public void ReturnToGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }
}