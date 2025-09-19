using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class UIPanelButton : UICustomButton
{
    [SerializeField] private UIPanelType _panelType;
    
    private UIPanelManager _panelManager;

    [Inject]
    public void Contsruct(UIPanelManager panelManager)
    {
        _panelManager = panelManager;
    }

    protected override void HandleButtonClick()
    {
        base.HandleButtonClick();
        _panelManager.CloseAll();
        _panelManager.Open<UIPanel>(_panelType);
        //_panelManager.ShowUIPanel(_panelType);
    }
}
