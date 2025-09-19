using UnityEngine;

public static class RequestQueueHub
{
    public static readonly AsyncRequestQueue<string> Http = new();
    public static readonly AsyncRequestQueue<Texture2D> Textures = new();

    private static readonly System.Collections.Generic.Dictionary<System.Type, object> _byType
        = new();

    public static AsyncRequestQueue<T> Get<T>()
    {
        var t = typeof(T);
        if (_byType.TryGetValue(t, out var q)) return (AsyncRequestQueue<T>)q;
        var created = new AsyncRequestQueue<T>();
        _byType[t] = created;
        return created;
    }
}
