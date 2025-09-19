using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UIImageFromURL : MonoBehaviour
{
    [Header("Target UI")]
    [SerializeField] private Image imageTarget;

    [Header("Source")]
    [SerializeField] private string imageUrl;
    [SerializeField] private bool loadOnStart = true;

    [Header("Options")]
    [Tooltip("Таймаут запроса в секундах")]
    [SerializeField] private int timeoutSeconds = 10;
    [Tooltip("Pixels Per Unit при создании спрайта")]
    [SerializeField] private float spritePixelsPerUnit = 100f;

    private TextureRequestService _textureRequestService;

    public const string QUEUE_ID = "IMAGE_LOADER";

    private void Start()
    {
        if (loadOnStart && !string.IsNullOrWhiteSpace(imageUrl))
            Load(imageUrl);
    }

    private void OnDisable()
    {
        Reset();
    }

    public void Load(string url)
    {
        _textureRequestService = new TextureRequestService();

        imageUrl = url;
        LoadAsync(url).Forget();

        Debug.Log("Started");
    }

    private async UniTaskVoid LoadAsync(string url)
    {
        var texture = await _textureRequestService.ProducerAsync(QUEUE_ID, url);
        if (imageTarget != null)
        {
            var rect = new Rect(0, 0, texture.width, texture.height);
            var pivot = new Vector2(0.5f, 0.5f);
            var sprite = Sprite.Create(texture, rect, pivot, spritePixelsPerUnit);
            imageTarget.sprite = sprite;

            var c = imageTarget.color;
            if (c.a == 0f) { c.a = 1f; imageTarget.color = c; }
        }
    }

    public void ResetImage()
    {
        imageTarget.sprite = null;
    }

    public void Reset()
    {
        _textureRequestService?.StopRequest();
        _textureRequestService = null;
        Debug.Log("Stopped");
    }
}
