using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class bottonManager : MonoBehaviour
{
    public static bottonManager Instance { get; private set; }

    [Tooltip("五子棋整块 UI 根物体（与 ModelOnclick 激活的 obj 一致，通常选带 Canvas 的根）")]
    public GameObject gomokuRoot;

    [Tooltip("未记录来源场景时，退出仍要加载的场景名（可选，需在 Build Settings 中）")]
    public string fallbackReturnSceneName = "";

    [Tooltip("按此键调用 exit（与按钮退出一致）")]
    public KeyCode exitKey = KeyCode.Escape;
    public GameObject loadInPanel;
    public Text title;
    public GameObject PlayingPanel;
    public GameObject PausePanel;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>是否有任一块五子棋相关面板处于显示状态（用于 ESC 等）。</summary>
    public bool IsChessUiOpen()
    {
        if (loadInPanel != null && loadInPanel.activeInHierarchy)
            return true;
        if (PlayingPanel != null && PlayingPanel.activeInHierarchy)
            return true;
        if (PausePanel != null && PausePanel.activeInHierarchy)
            return true;
        if (generate.Instance != null && generate.Instance.WinPanel != null &&
            generate.Instance.WinPanel.activeInHierarchy)
            return true;
        return false;
    }

    public void play()
    {
        loadInPanel.SetActive(false);
        PlayingPanel.SetActive(true);
        generate.Instance.state = generate.GameState.Play;
    }
    public void touch()
    {
        if (title != null)
        {
            title.text = "准备好了吗？点击开始！";
            title.raycastTarget = false;
        }
        if (loadInPanel != null)
        {
            var layer = loadInPanel.GetComponent<LoadInPanelEscape>();
            if (layer != null)
                layer.BringExitToFront();
        }
    }
    public void pause()
    {
        PlayingPanel.SetActive(false);
        PausePanel.SetActive(true);
        generate.Instance.state = generate.GameState.Pause;
    }
    public void reLoad()
    {
        if (generate.Instance.state == generate.GameState.End)
        {
            generate.Instance.WinPanel.SetActive(false);
        }
        generate.Instance.reLoad();
        contin();
    }
    public void back()
    {
        if (generate.Instance.state == generate.GameState.End)
        {
            reLoad();
        }
        PlayingPanel.SetActive(false);
        PausePanel.SetActive(false);
        loadInPanel.SetActive(true);
        generate.Instance.state = generate.GameState.Pause;
        if (title != null)
            title.text = "五子棋";
        if (loadInPanel != null)
        {
            var layer = loadInPanel.GetComponent<LoadInPanelEscape>();
            if (layer != null)
                layer.BringExitToFront();
        }
    }
    public void contin()
    {
        PausePanel.SetActive(false);
        PlayingPanel.SetActive(true);
        generate.Instance.state = generate.GameState.Play;
    }

    void Update()
    {
        if (exitKey == KeyCode.None)
            return;
        if (!Input.GetKeyDown(exitKey))
            return;
        if (!IsChessUiOpen())
            return;
        exit();
    }

    /// <summary>
    /// 清空棋盘、关闭提示与面板；若记录过来源场景则加载回去，否则只隐藏五子棋根物体。
    /// </summary>
    public void exit()
    {
        GameObject root = gomokuRoot;
        if (root == null)
        {
            Canvas c = GetComponentInParent<Canvas>();
            if (c != null)
                root = c.rootCanvas != null ? c.rootCanvas.gameObject : c.gameObject;
        }

        if (generate.Instance != null)
        {
            if (generate.Instance.WinPanel != null)
                generate.Instance.WinPanel.SetActive(false);
            if (generate.Instance.BlackTip != null)
                generate.Instance.BlackTip.SetActive(false);
            if (generate.Instance.WhiteTip != null)
                generate.Instance.WhiteTip.SetActive(false);
            generate.Instance.reLoad();
            generate.Instance.isBlack = 0;
            generate.Instance.setBWactive();
            generate.Instance.state = generate.GameState.Pause;
        }

        string returnScene = GomokuReturnContext.PreviousSceneName;
        if (string.IsNullOrEmpty(returnScene) && !string.IsNullOrEmpty(fallbackReturnSceneName))
            returnScene = fallbackReturnSceneName;

        if (!string.IsNullOrEmpty(returnScene))
        {
            GomokuReturnContext.Clear();
            SceneManager.LoadScene(returnScene);
            return;
        }

        if (PlayingPanel != null)
            PlayingPanel.SetActive(false);
        if (PausePanel != null)
            PausePanel.SetActive(false);
        if (loadInPanel != null)
            loadInPanel.SetActive(false);

        if (root != null)
            root.SetActive(false);
    }
}
