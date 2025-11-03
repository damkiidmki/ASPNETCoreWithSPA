const API_BASE_URL = 'http://localhost:5102';

export const weatherService = {
    async getWeatherForecast() {
        try {
            const response = await fetch(`${API_BASE_URL}/weatherforecast`, {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json',
                }
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error fetching weather data:', error);
            throw error;
        }
    }
};  