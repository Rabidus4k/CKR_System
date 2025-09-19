using System.Collections.Generic;
using UnityEngine;

public class DogsModel : Model
{
    public DogsModel(View view) : base(view) { }
    public DogsView DogsView => _view as DogsView;

    private List<BreedInfo> _breeds = new List<BreedInfo>();

    public void SetDogInfo(List<BreedInfo> breeds)
    {
        if (breeds == null)
        {
            _breeds.Clear();
            DogsView.ClearDogInfo();
        }
        else
        {
            _breeds = breeds;
            DogsView.UpdateDogInfo(breeds);
        }
    }
}
