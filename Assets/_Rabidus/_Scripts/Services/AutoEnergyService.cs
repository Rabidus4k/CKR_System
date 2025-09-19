using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using VInspector;
using Zenject;

public class AutoEnergyService : MonoBehaviour, IService
{
    [SerializeField] private float _energyAddInterval = 10f;
    [SerializeField] private int _energyBonus = 10;

    private ClickerController _clickerManager;
    private CancellationTokenSource _cts;

    [Inject]
    public void Construct(ClickerController clickerManager)
    {
        _clickerManager = clickerManager;
    }

    public void Process()
    {
        _clickerManager.AddEnergy(_energyBonus);
    }

    private void Start()
    {
        _cts = new CancellationTokenSource();
        StartEnergyIncrementation(_energyAddInterval);
    }

    private async UniTaskVoid StartEnergyIncrementation(float delay)
    {
        while (!_cts.IsCancellationRequested)
        {
            await UniTask.WaitForSeconds(delay, cancellationToken: _cts.Token);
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
