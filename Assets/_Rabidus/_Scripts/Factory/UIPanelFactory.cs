using System.Collections.Generic;
using UnityEngine;

public class UIPanelFactory
{
    private readonly UIPanelCatalog _catalog;
    private readonly Transform _parent;
    private readonly Dictionary<UIPanelType, IUIPanel> _cache = new();

    public UIPanelFactory(UIPanelCatalog catalog, Transform parent)
    {
        _catalog = catalog;
        _parent = parent;
    }

    public void AddExisting(UIPanelType id, UIPanel panel)
    {
        if (_cache.ContainsKey(id)) return;

        _cache[id] = panel;
    }

    public IUIPanel GetOrCreate(UIPanelType id)
    {
        if (_cache.TryGetValue(id, out var panel) && panel is Object o && o != null)
            return panel;

        var prefab = _catalog.GetPrefab(id);
        if (prefab == null)
        {
            Debug.LogError($"[UIPanelFactory] Prefab for '{id}' not found in catalog.");
            return null;
        }

        var instance = Object.Instantiate(prefab, _parent);
        instance.gameObject.name = $"{id} (UIPanel)";
        instance.gameObject.SetActive(true);
        _cache[id] = instance;
        return instance;
    }

    public T GetOrCreate<T>(UIPanelType id) where T : Component, IUIPanel
        => GetOrCreate(id) as T;
}
