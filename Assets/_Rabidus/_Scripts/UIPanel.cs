using UnityEngine;
using UnityEngine.Events;
using VInspector;

[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour, IUIPanel
{
    [SerializeField] private CanvasGroup _canvasGroup;

    public UnityAction OnShow;
    public UnityAction OnHide;

    public object OpenSender;
    public object CloseSender;

    protected bool _isShown = false;
    public bool IsShown => _isShown;

    [SerializeField] protected UIPanelType _Id;
    public UIPanelType Id => _Id;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }


    public virtual void ShowPanel(object sender = null)
    {
        if (_isShown) return;

        _isShown = true;

        _canvasGroup.alpha = 1;
        _canvasGroup.blocksRaycasts = true;

        OpenSender = sender;
        OnShow?.Invoke();
    }


    public virtual void HidePanel(object sender = null)
    {
        if (!_isShown) return;

        _isShown = false;

        _canvasGroup.alpha = 0;
        _canvasGroup.blocksRaycasts = false;

        CloseSender = sender;
        OnHide?.Invoke();
    }
    
    [Button]
    public void InstaShowPanel()
    {
        ShowPanel();
    }

    [Button]
    public void InstaHidePanel()
    {
        HidePanel();
    }
}
