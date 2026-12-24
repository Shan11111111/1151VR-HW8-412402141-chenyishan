using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameFlowUI : MonoBehaviour
{
    [Header("玩家")]
    public PlayerController player;

    [Header("開始畫面")]
    public GameObject startPanel;

    [Header("遊戲提示")]
    public TMP_Text noticeText;

    public float noticeDuration = 2f;

    [Header("失敗畫面")]
    public GameObject failurePanel;
    public TMP_Text failureText;

    [Header("重新開始")]
    public float restartDelay = 2f;

    private Coroutine noticeCoroutine;

    private bool isRestarting;

    void Start()
    {
        startPanel.SetActive(true);

        failurePanel.SetActive(false);

        noticeText.gameObject.SetActive(false);

        player.enabled = false;

        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        if (isRestarting) return;

        if (!startPanel.activeSelf) return;

        // 開始遊戲音效
        AudioManager.Instance?.PlayStart();

        startPanel.SetActive(false);

        player.enabled = true;

        Time.timeScale = 1f;
    }

    public void ShowNotice(string message)
    {
        if (isRestarting) return;

        if (noticeCoroutine != null)
        {
            StopCoroutine(noticeCoroutine);
        }

        noticeCoroutine =
            StartCoroutine(NoticeRoutine(message));
    }

    IEnumerator NoticeRoutine(string message)
    {
        noticeText.text = message;

        noticeText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(
            noticeDuration
        );

        noticeText.gameObject.SetActive(false);

        noticeCoroutine = null;
    }

    public void ShowFailure(string message)
    {
        if (isRestarting) return;

        isRestarting = true;

        if (noticeCoroutine != null)
        {
            StopCoroutine(noticeCoroutine);
        }

        noticeText.gameObject.SetActive(false);

        startPanel.SetActive(false);

        player.enabled = false;

        failureText.text = message;

        failurePanel.SetActive(true);

        Time.timeScale = 0f;

        StartCoroutine(RestartRoutine());
    }

    IEnumerator RestartRoutine()
    {
        yield return new WaitForSecondsRealtime(
            restartDelay
        );

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}