using UnityEngine;
using TNTruckSim.Physics;

namespace TNTruckSim.Weather
{
    public enum WeatherPreset
    {
        ClearSunny,
        Overcast,
        MonsoonRain,
        MorningFog
    }

    /// <summary>
    /// Controls dynamic Tamil Nadu time-of-day (Sunrise..Night), sky lighting, monsoon rain,
    /// fog, and wet-road tyre grip coupling.
    /// </summary>
    public class DayNightWeatherController : MonoBehaviour
    {
        [Range(0f, 24f)] public float timeOfDayHours = 9.5f;
        public float dayLengthMinutes = 24f;
        public WeatherPreset currentWeather = WeatherPreset.ClearSunny;

        public Light sunLight;
        public ParticleSystem rainParticles;
        public TruckPhysicsController playerTruck;

        public bool IsNight => timeOfDayHours < 6f || timeOfDayHours > 18.5f;

        private void Update()
        {
            float hoursPerSecond = 24f / Mathf.Max(1f, dayLengthMinutes * 60f);
            timeOfDayHours = (timeOfDayHours + Time.deltaTime * hoursPerSecond) % 24f;

            UpdateLighting();
            UpdateWeather();
        }

        public void SetWeather(WeatherPreset preset)
        {
            currentWeather = preset;
            UpdateWeather();
        }

        private void UpdateLighting()
        {
            if (sunLight == null) return;
            float sunAngle = (timeOfDayHours / 24f) * 360f - 90f;
            sunLight.transform.rotation = Quaternion.Euler(sunAngle, 155f, 0f);

            float dayFactor = Mathf.Clamp01(Mathf.Sin(((timeOfDayHours - 6f) / 12f) * Mathf.PI));
            float weatherDim = currentWeather == WeatherPreset.MonsoonRain ? 0.5f :
                               (currentWeather == WeatherPreset.Overcast ? 0.72f : 1f);
            sunLight.intensity = Mathf.Lerp(0.12f, 1.35f, dayFactor) * weatherDim;

            Color morningSunset = new Color(1f, 0.72f, 0.45f);
            Color noon = new Color(1f, 0.96f, 0.88f);
            Color night = new Color(0.25f, 0.32f, 0.55f);
            sunLight.color = dayFactor > 0.2f
                ? Color.Lerp(morningSunset, noon, (dayFactor - 0.2f) / 0.8f)
                : Color.Lerp(night, morningSunset, dayFactor / 0.2f);
        }

        private void UpdateWeather()
        {
            bool raining = currentWeather == WeatherPreset.MonsoonRain;
            if (rainParticles != null)
            {
                if (raining && !rainParticles.isPlaying) rainParticles.Play();
                else if (!raining && rainParticles.isPlaying) rainParticles.Stop();
            }

            RenderSettings.fog = currentWeather == WeatherPreset.MorningFog || raining;
            RenderSettings.fogDensity = currentWeather == WeatherPreset.MorningFog ? 0.018f : (raining ? 0.008f : 0.001f);

            if (playerTruck != null)
            {
                playerTruck.roadWetnessFactor = raining ? 0.85f : 0f;
            }
        }
    }
}
