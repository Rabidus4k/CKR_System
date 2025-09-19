using UnityEngine;
using UnityEngine.UI;

public class UIDogFactButton : UICustomButton
{
    [SerializeField] private TMPro.TextMeshProUGUI _factText;

    private AnimalFact _fact;
    private BreedInfo _breedInfo;
    private UIPanel _panel;

    public void Initialize(BreedInfo breedInfo, AnimalFact fact, UIPanel panel)
    {
        _breedInfo = breedInfo;
        _panel = panel;
        _fact = fact;
        _factText.SetText(fact.Body);
    }

    protected override void HandleButtonClick()
    {
        base.HandleButtonClick();
        OpenFactPanel();
    }

    private void OpenFactPanel()
    {
        if (_panel == null) return;

        if (_panel.OpenSender is UIPanelManager)
        {
            var factPanel = (_panel.OpenSender as UIPanelManager).Open<UIFactPopup>(UIPanelType.Popup);
            factPanel.Initialize(_breedInfo, _fact);
        }
    }
}
