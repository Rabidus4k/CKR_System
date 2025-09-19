using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

public sealed class BreedInfo
{
    public string Id;
    public string Name;
    public string Description;
    public int LifeMin;
    public int LifeMax;
    public int MaleWeightMin;
    public int MaleWeightMax;
    public int FemaleWeightMin;
    public int FemaleWeightMax;
    public bool Hypoallergenic;
    public string GroupId;
}

public static class DogApiParser
{
    private sealed class ApiResponse
    {
        public List<DataItem> data;
    }

    private sealed class DataItem
    {
        public string id;
        public string type;
        public Attributes attributes;
        public Relationships relationships;
    }

    private sealed class Attributes
    {
        public string name;
        public string description;
        public Range life;
        public Range male_weight;
        public Range female_weight;
        public bool hypoallergenic;
    }

    private sealed class Range { public int max; public int min; }

    private sealed class Relationships
    {
        public GroupRel group;
    }

    private sealed class GroupRel
    {
        public RelData data;
    }

    private sealed class RelData
    {
        public string id;
        public string type;
    }
    
    public static List<BreedInfo> ParseBreeds(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        var root = JsonConvert.DeserializeObject<ApiResponse>(json);
        var list = new List<BreedInfo>();

        if (root?.data != null)
        {
            foreach (var d in root.data)
            {
                var a = d.attributes;
                if (a == null) continue;

                list.Add(new BreedInfo
                {
                    Id = d.id,
                    Name = a.name,
                    Description = a.description,
                    LifeMin = a.life?.min ?? 0,
                    LifeMax = a.life?.max ?? 0,
                    MaleWeightMin = a.male_weight?.min ?? 0,
                    MaleWeightMax = a.male_weight?.max ?? 0,
                    FemaleWeightMin = a.female_weight?.min ?? 0,
                    FemaleWeightMax = a.female_weight?.max ?? 0,
                    Hypoallergenic = a.hypoallergenic,
                    GroupId = d.relationships?.group?.data?.id
                });
            }
        }

        return list;
    }
}
