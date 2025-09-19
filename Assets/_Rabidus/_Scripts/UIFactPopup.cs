using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class UIFactPopup : UIPanel
{
    [SerializeField] private TMPro.TextMeshProUGUI _headerText;
    [SerializeField] private TMPro.TextMeshProUGUI _factText;
    [SerializeField] private RectTransform _rect;

    public void Initialize(BreedInfo breedInfo, AnimalFact fact)
    {
        _headerText.SetText(breedInfo.Name);
        _factText.SetText(fact.Body);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
    }
}
