using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using VInspector;

public class DogsController : Controller
{
    public const string QUEUE_ID = "DOGS_BREEDS_LOADER";

    public const string DOGS_BREEDS_API_URL = "https://dogapi.dog/api/v2/breeds";
    public const string DOGS_FACTS_API_URL = "https://dogapi.dog/api/v2/facts?limit=5";

    public DogsView DogsView => _view as DogsView;
    public DogsModel DogsModel => _model as DogsModel;

    private StringRequestService _breedsService;
    private StringRequestService _factsService;

    private void OnEnable()
    {
        DogsView.OnShow += GetBreedInfo;
        DogsView.OnHide += Reset;
        DogsView.OnShowFacts += GetFactsByBreed;
    }

    private void OnDisable()
    {
        DogsView.OnShow -= GetBreedInfo;
        DogsView.OnHide -= Reset;
        DogsView.OnShowFacts -= GetFactsByBreed;

        Reset();
    }

    private void Awake()
    {
        Model model = new DogsModel(DogsView);
        _model = model;
    }

    private void GetFactsByBreed(BreedInfo breed)
    {
        _factsService = new StringRequestService();

        GetFactsByBreedAsync(breed).Forget();

        List<string> debugFacts = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            debugFacts.Add($"Fact {i}");
        }
    }

    private async UniTaskVoid GetFactsByBreedAsync(BreedInfo breed)
    {
        string json = await _breedsService.ProducerAsync(QUEUE_ID, DOGS_FACTS_API_URL);

        var facts = AnimalFactsParser.Parse(json);
        DogsView.UpdateDogFacts(breed, facts);
    }

    [Button]
    private void GetBreedInfo()
    {
        DogsModel.SetDogInfo(null);

        _breedsService = new StringRequestService();

        GetBreedInfoAsync().Forget();
        Debug.Log("Started");
    }

    private async UniTaskVoid GetBreedInfoAsync()
    {
        string json = await _breedsService.ProducerAsync(QUEUE_ID, DOGS_BREEDS_API_URL);
        var breeds = DogApiParser.ParseBreeds(json);

        DogsModel.SetDogInfo(breeds);
    }

    [Button]
    private void Reset()
    {
        _breedsService?.StopRequest();
        _factsService?.StopRequest();

        _breedsService = null;
        _factsService = null;

        Debug.Log("Stopped");
    }
}
