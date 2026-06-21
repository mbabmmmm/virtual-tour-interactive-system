using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ClickToRevealVideo : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RawImage rawImage;

    [Header("Behavior")]
    [SerializeField] private bool firstClickOnlyPlay = true;
    [SerializeField] private bool prepareOnStart = true;
    [SerializeField] private bool restartWhenFinished = false;
    [SerializeField] private bool hideBeforeFirstClick = true;

    [Header("Finish Options")]
    [SerializeField] private bool hideAfterFinish = true;        // ????????????????
    [SerializeField] private bool allowReplayAfterFinish = true; // ????????????????????

    [Header("WebGL Video Source")]
    [SerializeField] private bool useUrlForWebGL = true;
    [Tooltip("If set, WebGL uses this absolute URL directly.")]
    [SerializeField] private string webglVideoUrl = "";
    [Tooltip("Used when webglVideoUrl is empty. Example: videos/intro.mp4")]
    [SerializeField] private string streamingAssetsRelativePath = "videos/intro.mp4";

    private bool hasStarted = false;
    private bool isPrepared = false;
    private RectTransform rectTransform;
    private Canvas parentCanvas;

    private void Awake()
    {
        if (videoPlayer == null) videoPlayer = GetComponentInChildren<VideoPlayer>(true);
        if (rawImage == null) rawImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>(true);

        if (hideBeforeFirstClick)
            SetRawImageVisible(false);

        if (rawImage != null)
            rawImage.raycastTarget = true; // ????????????
    }

    private void Update()
    {
        // Extra fallback for cases where EventSystem callback is swallowed.
        if (Input.GetMouseButtonDown(0) && IsPointerInsideThisRect())
        {
            HandleClickPlay();
        }
    }

    private void Start()
    {
        EnsureUiClickSupport();

        if (videoPlayer == null)
        {
            Debug.LogError("ClickToRevealVideo: ????? VideoPlayer ??????");
            return;
        }

        videoPlayer.playOnAwake = false;
        ConfigureVideoSourceForPlatform();
        videoPlayer.loopPointReached += OnVideoFinished;

        if (prepareOnStart)
        {
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += OnPrepared;
        }
    }

    private void EnsureUiClickSupport()
    {
        if (parentCanvas != null && parentCanvas.renderMode == RenderMode.WorldSpace && parentCanvas.worldCamera == null)
        {
            parentCanvas.worldCamera = ActiveCameraResolver.ResolveInteractionCamera();
        }

        if (parentCanvas != null && parentCanvas.GetComponent<GraphicRaycaster>() == null)
        {
            parentCanvas.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    private void ConfigureVideoSourceForPlatform()
    {
        if (videoPlayer == null)
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        if (!useUrlForWebGL)
        {
            return;
        }

        string resolvedUrl = webglVideoUrl;
        if (string.IsNullOrWhiteSpace(resolvedUrl))
        {
            if (string.IsNullOrWhiteSpace(streamingAssetsRelativePath))
            {
                Debug.LogWarning("ClickToRevealVideo: WebGL URL is empty. Please set webglVideoUrl or streamingAssetsRelativePath.");
                return;
            }

            string cleanRelative = streamingAssetsRelativePath.TrimStart('/', '\\');
            resolvedUrl = Application.streamingAssetsPath + "/" + cleanRelative;
        }

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = resolvedUrl;
        videoPlayer.clip = null;
#endif
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.prepareCompleted -= OnPrepared;
            videoPlayer.prepareCompleted -= OnPreparedAndPlay;
        }
    }

    private void OnPrepared(VideoPlayer vp)
    {
        isPrepared = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        HandleClickPlay();
    }

    public void TriggerByGlobalClick()
    {
        HandleClickPlay();
    }

    private void OnMouseDown()
    {
        // Fallback for world-space objects/colliders when UI pointer events do not fire.
        HandleClickPlay();
    }

    private bool IsPointerInsideThisRect()
    {
        if (rectTransform == null) return false;
        Camera eventCamera = null;
        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            eventCamera = parentCanvas.worldCamera != null
                ? parentCanvas.worldCamera
                : ActiveCameraResolver.ResolveInteractionCamera();
        }
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, eventCamera);
    }

    private void HandleClickPlay()
    {
        if (videoPlayer == null) return;

        SetRawImageVisible(true);

        if (firstClickOnlyPlay)
        {
            if (!hasStarted)
            {
                PlayVideo();
                hasStarted = true;
            }
            return;
        }

        if (videoPlayer.isPlaying) videoPlayer.Pause();
        else PlayVideo();
    }

    private void PlayVideo()
    {
        if (prepareOnStart && !isPrepared && !videoPlayer.isPrepared)
        {
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted -= OnPreparedAndPlay;
            videoPlayer.prepareCompleted += OnPreparedAndPlay;
            return;
        }

        videoPlayer.Play();
    }

    private void OnPreparedAndPlay(VideoPlayer vp)
    {
        videoPlayer.prepareCompleted -= OnPreparedAndPlay;
        isPrepared = true;
        videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (hideAfterFinish)
            SetRawImageVisible(false);

        if (allowReplayAfterFinish)
            hasStarted = false;

        if (restartWhenFinished)
        {
            vp.frame = 0;
            vp.Play();
        }
    }

    private void SetRawImageVisible(bool visible)
    {
        if (rawImage == null) return;
        Color c = rawImage.color;
        c.a = visible ? 1f : 0f;
        rawImage.color = c;
    }
}