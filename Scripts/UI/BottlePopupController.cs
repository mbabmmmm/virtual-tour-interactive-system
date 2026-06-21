using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BottlePopupController : MonoBehaviour
{
    [Header("Popup Root")]
    [SerializeField] private GameObject popupRoot; // BottlePopupRoot

    [Header("Panels")]
    [SerializeField] private GameObject modelPanel; // ModelPanel
    [SerializeField] private GameObject introPanel; // IntroPanel
    [SerializeField] private TMP_Text introTextUI;  // IntroText (TMP)
    [SerializeField] private TMP_InputField introInputField; // Optional: if IntroText is an input field, hide caret

    [Header("3D Preview")]
    [SerializeField] private Transform previewRoot; // PreviewRoot
    [SerializeField] private Camera previewCamera;  // PreviewCamera
    [SerializeField] private RawImage previewRawImage; // PreviewRawImage
    [SerializeField] private RenderTexture previewRenderTexture; // RT_BottlePreview
    [SerializeField] private bool forceTransparentPreviewBackground = true;
    [SerializeField] private int previewLayer = 3;  // ??? Preview3D ????=3
    [SerializeField] private Vector3 cloneLocalPosition = Vector3.zero;
    [SerializeField] private Vector3 cloneLocalScale = Vector3.one;

    [Header("Intro Text")]
    [SerializeField] private string welcomeText = "????????????????";

    private Button btnModel;
    private Button btnIntro;
    private Button btnClose;

    private GameObject currentClone;
    private string currentIntroText = "???????";

    private void Awake()
    {
        AutoWireUI();
        EnsurePreviewPipeline();

        if (popupRoot != null) popupRoot.SetActive(false);
        if (modelPanel != null) modelPanel.SetActive(false);
        if (introPanel != null) introPanel.SetActive(false);
    }

    private void AutoWireUI()
    {
        if (popupRoot == null) popupRoot = gameObject;

        if (modelPanel == null)
        {
            var t = popupRoot.transform.Find("ModelPanel");
            if (t) modelPanel = t.gameObject;
        }

        if (previewRawImage == null && modelPanel != null)
        {
            var t = modelPanel.transform.Find("PreviewRawImage");
            if (t) previewRawImage = t.GetComponent<RawImage>();
        }

        if (introPanel == null)
        {
            var t = popupRoot.transform.Find("IntroPanel");
            if (t) introPanel = t.gameObject;
        }

        if (introTextUI == null)
        {
            var t = popupRoot.transform.Find("IntroPanel/Scroll View/Viewport/Content/IntroText");
            if (t) introTextUI = t.GetComponent<TMP_Text>();
        }

        if (introInputField == null)
        {
            var t = popupRoot.transform.Find("IntroPanel/Scroll View/Viewport/Content/IntroText");
            if (t) introInputField = t.GetComponent<TMP_InputField>();
        }

        if (introInputField != null)
        {
            introInputField.customCaretColor = true;
            introInputField.caretColor = new Color(1f, 1f, 1f, 0f);
            introInputField.caretWidth = 0;
            introInputField.readOnly = true;
        }

        if (previewCamera == null)
        {
            GameObject go = GameObject.Find("PreviewCamera");
            if (go != null) previewCamera = go.GetComponent<Camera>();
        }

        if (previewRenderTexture == null)
        {
            if (previewRawImage != null && previewRawImage.texture is RenderTexture rawRt)
            {
                previewRenderTexture = rawRt;
            }
            else if (previewCamera != null && previewCamera.targetTexture != null)
            {
                previewRenderTexture = previewCamera.targetTexture;
            }
        }

        btnModel = FindButton("TopBar/BtnModel");
        btnIntro = FindButton("TopBar/BtnIntro");
        btnClose = FindButton("TopBar/BtnClose");

        if (btnModel != null)
        {
            btnModel.onClick.RemoveListener(ShowModelPanel);
            btnModel.onClick.AddListener(ShowModelPanel);
            btnModel.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        if (btnIntro != null)
        {
            btnIntro.onClick.RemoveListener(ShowIntroPanelWithIntroText);
            btnIntro.onClick.AddListener(ShowIntroPanelWithIntroText);
            btnIntro.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        if (btnClose != null)
        {
            btnClose.onClick.RemoveListener(ClosePopup);
            btnClose.onClick.AddListener(ClosePopup);
            btnClose.navigation = new Navigation { mode = Navigation.Mode.None };
        }
    }

    private Button FindButton(string pathUnderPopupRoot)
    {
        var t = popupRoot != null ? popupRoot.transform.Find(pathUnderPopupRoot) : null;
        return t ? t.GetComponent<Button>() : null;
    }

    public void Open(GameObject sourceBottle, string introText)
    {
        if (sourceBottle == null || popupRoot == null || previewRoot == null) return;

        currentIntroText = string.IsNullOrWhiteSpace(introText) ? "???????" : introText;

        popupRoot.SetActive(true);
        EnsurePreviewPipeline();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        // ???????? IntroPanel??????????????
        if (introTextUI != null) introTextUI.text = welcomeText;
        ShowIntroPanelOnly();

        // ???????????????
        if (currentClone != null)
        {
            Destroy(currentClone);
            currentClone = null;
        }

        currentClone = Instantiate(sourceBottle, previewRoot);
        currentClone.transform.localPosition = cloneLocalPosition;
        currentClone.transform.localRotation = Quaternion.identity;
        currentClone.transform.localScale = cloneLocalScale;

        SetLayerRecursively(currentClone, previewLayer);

        var click = currentClone.GetComponent<BottleClickOpenPopup>();
        if (click != null) click.enabled = false;
    }

    public void ShowModelPanel()
    {
        if (modelPanel != null) modelPanel.SetActive(true);
        if (introPanel != null) introPanel.SetActive(false);
    }

    // ??????????????��? IntroPanel ???????????????
    private void ShowIntroPanelWithIntroText()
    {
        if (introTextUI != null) introTextUI.text = currentIntroText;
        ShowIntroPanelOnly();
    }

    // ???? IntroPanel???????????
    private void ShowIntroPanelOnly()
    {
        if (modelPanel != null) modelPanel.SetActive(false);
        if (introPanel != null) introPanel.SetActive(true);
    }

    public void ClosePopup()
    {
        if (popupRoot != null) popupRoot.SetActive(false);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        if (currentClone != null)
        {
            Destroy(currentClone);
            currentClone = null;
        }
    }

    private void EnsurePreviewPipeline()
    {
        if (previewCamera == null || previewRawImage == null)
        {
            return;
        }

        if (previewRenderTexture == null)
        {
            if (previewRawImage.texture is RenderTexture rawRt)
            {
                previewRenderTexture = rawRt;
            }
            else if (previewCamera.targetTexture != null)
            {
                previewRenderTexture = previewCamera.targetTexture;
            }
        }

        if (previewRenderTexture != null)
        {
            if (previewCamera.targetTexture != previewRenderTexture)
            {
                previewCamera.targetTexture = previewRenderTexture;
            }
            if (previewRawImage.texture != previewRenderTexture)
            {
                previewRawImage.texture = previewRenderTexture;
            }
        }

        if (forceTransparentPreviewBackground)
        {
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        }

        if (!previewCamera.enabled)
        {
            previewCamera.enabled = true;
        }
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
}