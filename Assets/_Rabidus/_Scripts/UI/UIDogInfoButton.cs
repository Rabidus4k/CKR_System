using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VInspector;

[RequireComponent(typeof(Button))]
public class UIDogInfoButton : UICustomButton
{
    [Tab("Base Settings")]
    [SerializeField] private TMPro.TextMeshProUGUI _indexText;
    [SerializeField] private TMPro.TextMeshProUGUI _nameText;
    [SerializeField] private GameObject _progressBadget;

    [Tab("Facts Settings")]
    [SerializeField] private UIDogFactButton _factButtonPrefab;
    [SerializeField] private RectTransform _factsContainer;

    public bool IsFactsShown { get; private set; }
    public bool IsFactsInitialized { get; private set; }

    private List<UIDogFactButton> _spawnedButtons = new List<UIDogFactButton>();

    private BreedInfo _breedInfo;
    private int _index = 0;

    private RectTransform _parentRect;
    private UIPanel _panel;

    protected override void Awake()
    {
        base.Awake();
        _parentRect = transform.parent.GetComponent<RectTransform>();
    }

    public void Initialize(int index, BreedInfo breedInfo, UIPanel panel)
    {
        _panel = panel;
        _index = index;
        _breedInfo = breedInfo;

        _nameText.SetText(breedInfo.Name);
        _indexText.SetText(index.ToString());
    }

    protected override void HandleButtonClick()
    {
        base.HandleButtonClick();

        if (!IsFactsInitialized)
            _progressBadget.SetActive(true);

        if (_spawnedButtons == null || _spawnedButtons.Count == 0 || !IsFactsInitialized) return;

        IsFactsShown = !IsFactsShown;

        foreach (var button in _spawnedButtons)
        {
            button.gameObject.SetActive(IsFactsShown);
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate(_factsContainer);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_parentRect);
    }

    public void ShowFacts(List<AnimalFact> facts)
    {
        if (_spawnedButtons != null)
        {
            foreach (var button in _spawnedButtons)
            {
                Destroy(button.gameObject);
            }
            _spawnedButtons.Clear();
        }

        foreach (var fact in facts)
        {
            var factButton = Instantiate(_factButtonPrefab, _factsContainer);
            factButton.Initialize(_breedInfo, fact, _panel);

            _spawnedButtons.Add(factButton);
        }

        IsFactsInitialized = true;
        _progressBadget.SetActive(false);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_factsContainer);
    }
}
