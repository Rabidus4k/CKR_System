using System.Collections.Generic;
using UnityEngine;
using VInspector;
using static UnityEngine.Rendering.DebugUI;

public enum UIPanelType
{
    Clicker,
    Weather,
    Dogs,
    Popup
}

public class UIPanelManager : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<UIPanelType, UIPanel> _UIPanelBindings = new SerializedDictionary<UIPanelType, UIPanel>();
    [SerializeField] private UIPanelCatalog catalog;
    [SerializeField] private RectTransform _panelRoot;

    [SerializeField] private UIPanelType _defaultPanelType = UIPanelType.Clicker;

    private readonly HashSet<IUIPanel> _open = new();

    private UIPanelFactory _factory;

    private void Awake()
    {
        _factory = new UIPanelFactory(catalog, _panelRoot);

        foreach (var item in _UIPanelBindings)
        {
            _factory.AddExisting(item.Key, item.Value);
        }
    }

    private void Start()
    {
        Open<UIPanel>(_defaultPanelType);
    }

    public T Open<T>(UIPanelType id, bool closeAll = false) where T : Component, IUIPanel
    {
        var p = _factory.GetOrCreate<T>(id);
        if (p == null) return null;
        if (!p.IsShown) 
        {
            p.ShowPanel(this);
            _open.Add(p);
        }
        return p;
    }

    public void Close(UIPanelType id)
    {
        var p = _factory.GetOrCreate(id);
        if (p != null && p.IsShown)
        { 
            p.HidePanel(this);
            _open.Remove(p); 
        }
    }

    public void CloseAll()
    {
        foreach (var p in _open) 
            p.HidePanel();
        _open.Clear();
    }

    public bool IsOpen(UIPanelType id) => _factory.GetOrCreate(id)?.IsShown == true;
}
