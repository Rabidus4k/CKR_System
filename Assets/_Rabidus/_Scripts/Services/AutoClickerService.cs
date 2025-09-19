using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using VInspector;
using Zenject;

public class AutoClickerService : MonoBehaviour, IClicker, IService
{
    [SerializeField] private float _delay = 3f;

    private ClickerController _clickerManager;
    private CancellationTokenSource _cts;

    [Inject]
    public void Construct(ClickerController clickerManager)
    {
        _clickerManager = clickerManager;
    }

    private void Start()
    {
        _cts = new CancellationTokenSource();
        StartAutoClick();
    }

    public void Process()
    {
        Click();
    }

    public void Click()
    {
        _clickerManager?.AddClick();
    }

    private async UniTaskVoid StartAutoClick()
    {
        while (!_cts.IsCancellationRequested)
        {
            await UniTask.WaitForSeconds(_delay, cancellationToken: _cts.Token);
            Process();
        }
    }

    [Button]
    private void Stop()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}
