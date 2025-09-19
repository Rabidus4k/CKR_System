using System.Collections.Generic;
using Newtonsoft.Json;

public sealed class AnimalFact
{
    public string Id;
    public string Body;
}

public static class AnimalFactsParser
{
    private sealed class Root { public List<Item> data; }
    private sealed class Item
    {
        public string id;
        public string type;
        public Attr attributes;
    }
    private sealed class Attr { public string body; }

    public static List<AnimalFact> Parse(string json)
    {
        var result = new List<AnimalFact>();
        if (string.IsNullOrWhiteSpace(json)) return result;

        var root = JsonConvert.DeserializeObject<Root>(json);
        if (root?.data == null) return result;

        foreach (var it in root.data)
        {
            var body = it?.attributes?.body;
            if (string.IsNullOrWhiteSpace(body)) continue;

            result.Add(new AnimalFact
            {
                Id = it.id,
                Body = body.Trim()
            });
        }
        return result;
    }
}
