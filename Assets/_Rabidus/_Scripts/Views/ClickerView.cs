using UnityEngine;

public class ClickerView : View
{
    [SerializeField] private TMPro.TextMeshProUGUI _clickText;
    [SerializeField] private TMPro.TextMeshProUGUI _energyText;

    public void UpdateClicks(int value)
    {
        _clickText.SetText(value.ToString());
    }

    public void UpdateEnergy(int value)
    {
        _energyText.SetText(value.ToString());
    }
}
