# Clima Agora API

API de backend do projeto **Clima Agora**, responsável por fornecer dados de clima em tempo real consumidos pelo frontend Angular. Integra com a [OpenWeather API](https://openweathermap.org/api) para fornecer informações como temperatura, umidade, sensação térmica e clima atual de cidades.

---

## Funcionalidades

- Buscar cidades por nome.  
- Consultar clima atual por latitude e longitude.  
- Suporte a unidades métricas (`metric`) e imperiais (`imperial`).  

---

## Endpoints

1. **Buscar cidades**:  
GET /api/weather/locations?city={nomeCidade}

css
Copiar código
Retorna uma lista de cidades que correspondem ao nome informado, por exemplo:
```json
{
  "cities": [
    { "name": "São Paulo", "state": "SP", "lat": -23.55, "lon": -46.63 }
  ]
}
Clima atual:

pgsql
Copiar código
GET /api/weather/current?lat={latitude}&lon={longitude}&units={metric|imperial}
Retorna os dados de clima da cidade selecionada, por exemplo:

json
Copiar código
{
  "weather": [
    { "main": "Clouds", "description": "nublado", "icon": "04n" }
  ],
  "main": {
    "temp": 16.54,
    "feels_like": 16.5,
    "humidity": 86
  }
}
Como rodar
Clone o repositório:

bash
Copiar código
git clone https://github.com/seu-usuario/clima-agora-api.git
Configure a variável de ambiente com sua API Key do OpenWeather:

bash
Copiar código
setx OPENWEATHER_API_KEY "SUA_CHAVE_AQUI" # Windows
export OPENWEATHER_API_KEY="SUA_CHAVE_AQUI" # Linux/macOS
Execute o projeto:

bash
Copiar código
dotnet run
Acesse os endpoints em:

bash
Copiar código
http://localhost:5000/api/weather
