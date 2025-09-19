using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;

public class ManualClickerService : MonoBehaviour, IClicker, IService
{
    [SerializeField] private Button _clickerButton;

    private ClickerController _clickerManager;

    private void OnEnable() => _clickerButton.onClick.AddListener(Process);

    private void OnDisable() => _clickerButton.onClick.RemoveListener(Process);

    [Inject]
    public void Construct(ClickerController clickerManager)
    {
        _clickerManager = clickerManager;
    }

    public void Click()
    {
        _clickerManager?.AddClick();
    }

    public void Process()
    {
        Click();
    }
}
