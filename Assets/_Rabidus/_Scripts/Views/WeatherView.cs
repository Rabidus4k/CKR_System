using UnityEngine;

public class WeatherView : View
{
    [SerializeField] private UIImageFromURL _imageLoader;
    [SerializeField] private TMPro.TextMeshProUGUI _dateText;
    [SerializeField] private TMPro.TextMeshProUGUI _temperatureText;

    public void UpdateWeather(WeatherDto weather)
    {
        if (weather == null)
        {
            _imageLoader.ResetImage();
            _dateText.SetText(string.Empty);
            _temperatureText.SetText(string.Empty);
        }
        else
        {
            _imageLoader.Load(weather.IconURL);
            _dateText.SetText(weather.Date.Date.ToString());
            _temperatureText.SetText($"{weather.Temperature}°{weather.Unit}");
        }
    }
}
