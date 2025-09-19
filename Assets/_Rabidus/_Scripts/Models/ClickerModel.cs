using UnityEngine;

public class ClickerModel : Model
{
    public ClickerView ClickerView => _view as ClickerView;

    private int _clicks = 0;
    public int Clicks 
    {
        get => _clicks;
        set
        {
            _clicks = value;
            ClickerView.UpdateClicks(_clicks);
        }
    }

    private int _energy = 0;
    public int Energy
    {
        get => _energy;
        set
        {
            _energy = value;
            ClickerView.UpdateEnergy(_energy);
        }
    }

    public ClickerModel(View view) : base(view) { }
}
