using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DogsView : View
{
    [SerializeField] private RectTransform _container;
    [SerializeField] private UIDogInfoButton _uiButtonPrefab;
    [SerializeField] private int _showCount = 10;
    [SerializeField] private GameObject _progressBadget;

    private Dictionary<BreedInfo, UIDogInfoButton> _buttonBindins = new Dictionary<BreedInfo, UIDogInfoButton>();

    public UnityAction<BreedInfo> OnShowFacts;

    public void UpdateDogInfo(List<BreedInfo> breeds)
    {
        if (breeds.Count == 0) return;

        _progressBadget.SetActive(false);

        for (int i = 0; i < Mathf.Min(_showCount, breeds.Count); i++)
        {
            var b = breeds[i];
            var button = Instantiate(_uiButtonPrefab, _container);
            button.Initialize(i + 1, b, this);

            button.OnClicked += () =>
            {
                if (!button.IsFactsInitialized)
                    OnShowFacts?.Invoke(b);
            };

            _buttonBindins.Add(b, button);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_container);
    }

    public void UpdateDogFacts(BreedInfo breed, List<AnimalFact> facts)
    {
        if (!_buttonBindins.ContainsKey(breed)) return;

        _buttonBindins[breed].ShowFacts(facts);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_container);
    }

    public void ClearDogInfo()
    {
        foreach (var button in _buttonBindins)
        {
            button.Value.OnClicked = null;
            Destroy(button.Value.gameObject);
        }

        _buttonBindins.Clear();
        _progressBadget.SetActive(true);
    }

}
