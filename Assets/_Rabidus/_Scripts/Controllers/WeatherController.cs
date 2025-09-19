using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using VInspector;

public class WeatherController : Controller
{
    [SerializeField] private float _requestDelay = 5f;
    
    public const string QUEUE_ID = "WEATHER_LOADER";
    public const string WEATHER_API_URL = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";

    public WeatherView WeatherView => _view as WeatherView;
    public WeatherModel WeatherModel => _model as WeatherModel;

    private bool _started = false;

    private StringRequestService _weatherRequestService;

    private void OnEnable()
    {
        WeatherView.OnShow += StartRecieveWeatherInfo;
        WeatherView.OnHide += StopRecieveWeatherInfo;
    }

    private void OnDisable()
    {
        WeatherView.OnShow -= StartRecieveWeatherInfo;
        WeatherView.OnHide -= StopRecieveWeatherInfo;
        StopRecieveWeatherInfo();
    }

    private void Awake()
    {
        Model model = new WeatherModel(WeatherView);
        _model = model;
    }

    private async UniTask StartRecieveWeatherInfoAsync()
    {
        try
        {
            while (_weatherRequestService != null)
            {
                string json = await _weatherRequestService.ProducerAsync(QUEUE_ID, WEATHER_API_URL);

                if (json != null && json != default)
                {
                    var items = WeatherParser.Parse(json, makeCelsius: false);
                    if (items.Count > 0)
                    {
                        var p0 = items[0];
                        WeatherModel.SetWeather(p0);
                    }
                }

                await UniTask.Delay(TimeSpan.FromSeconds(_requestDelay));
            }
        }
        catch (OperationCanceledException) { }
        finally
        {
            _started = false;
        }
    }

    [Button]
    private void StartRecieveWeatherInfo()
    {
        if (_started) return;

        _started = true;

        WeatherModel.SetWeather(null);
        _weatherRequestService = new StringRequestService();

        StartRecieveWeatherInfoAsync().Forget();

        Debug.Log("Started");
    }

    [Button]
    private void StopRecieveWeatherInfo()
    {
        if (!_started) return;

        _weatherRequestService?.StopRequest();
        _weatherRequestService = null;

        _started = false;
        Debug.Log("Stopped");
    }
}
