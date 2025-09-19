using UnityEngine;

public class WeatherModel : Model
{
    public WeatherModel(View view) : base(view) {}
    public WeatherView WeatherView => _view as WeatherView;

    private WeatherDto _currentWeather;
    public void SetWeather(WeatherDto weather)
    {
        _currentWeather = weather;
        WeatherView.UpdateWeather(weather);
    }
}
