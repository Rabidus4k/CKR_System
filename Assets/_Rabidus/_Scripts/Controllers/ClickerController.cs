using UnityEngine;
using VInspector;

public class ClickerController : Controller
{
    [Tab("Click Settings")]
    [SerializeField] private int _startClicks = 0;
    [Tab("Energy Settings")]
    [SerializeField] private int _startEnergy = 100;
    [SerializeField] private int _maxEnergy = 1000;
    [SerializeField] private int _energyPerClick = 1;

    public ClickerView ClickerView => _view as ClickerView;
    public ClickerModel ClickerModel => _model as ClickerModel;

    private void Awake()
    {
        Model model = new ClickerModel(ClickerView);
        _model = model;
    }

    private void Start()
    {
        ClickerModel.Clicks = _startClicks;
        ClickerModel.Energy = _startEnergy;
    }

    public void AddClick(int value = 1)
    {
        if (ClickerModel.Energy == 0) return;

        ClickerModel.Clicks += value;
        ReduceEnergy(1);
    }

    public void AddEnergy(int value)
    {
        if (value <= 0) return;

        ClickerModel.Energy = Mathf.Clamp(ClickerModel.Energy + value, 0, _maxEnergy);
    }

    public void ReduceEnergy(int value)
    {
        if (value <= 0) return;
        if (ClickerModel.Energy - value < 0) return;

        ClickerModel.Energy = Mathf.Clamp(ClickerModel.Energy - value, 0, _maxEnergy);
    }
}
