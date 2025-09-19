using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "UI/UIPanel Catalog", fileName = "UIPanelCatalog")]
public class UIPanelCatalog : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public UIPanelType id;
        public UIPanel prefab;
    }

    [SerializeField] private List<Entry> entries = new();

    private Dictionary<UIPanelType, UIPanel> _map;
    public UIPanel GetPrefab(UIPanelType id)
    {
        _map ??= Build();
        return _map.TryGetValue(id, out var p) ? p : null;
    }

    private Dictionary<UIPanelType, UIPanel> Build()
    {
        var d = new Dictionary<UIPanelType, UIPanel>();
        foreach (var e in entries)
            if (e.prefab != null && !d.ContainsKey(e.id)) d.Add(e.id, e.prefab);
        return d;
    }
}
