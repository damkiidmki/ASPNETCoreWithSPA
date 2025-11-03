import { useState, useEffect } from 'react';
import { weatherService } from '../services/weatherService';

const WeatherComponent = () => {
    const [weatherData, setWeatherData] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchWeather = async () => {
            try {
                setLoading(true);
                const data = await weatherService.getWeatherForecast();
                setWeatherData(data);
            } catch (err) {
                setError(err.message);
            } finally {
                setLoading(false);
            }
        };

        fetchWeather();
    }, []);

    if (loading) return <div>Loading weather data...</div>;
    if (error) return <div>Error: {error}</div>;

    return (
        <div>
            <h2>Weather Forecast</h2>
            <div>
                {weatherData.map((forecast, index) => (
                    <div key={index} style={{ marginBottom: '10px', padding: '10px', border: '1px solid #ccc' }}>
                        <p><strong>Date:</strong> {new Date(forecast.date).toLocaleDateString()}</p>
                        <p><strong>Temperature:</strong> {forecast.temperatureC}°C / {forecast.temperatureF}°F</p>
                        <p><strong>Summary:</strong> {forecast.summary}</p>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default WeatherComponent;