using UnityEngine;
using Zenject;

public sealed class GameInstaller : MonoInstaller
{
    [SerializeField] private ClickerController _clickerManager;
    [SerializeField] private UIPanelManager _panelManager;

    public override void InstallBindings()
    {
        this.Container.Bind<ClickerController>().FromInstance(_clickerManager).AsSingle();
        this.Container.Bind<UIPanelManager>().FromInstance(_panelManager).AsSingle();
    }
}
