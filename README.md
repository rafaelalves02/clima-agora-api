# Clima Agora API

API de backend do projeto **Clima Agora**, responsável por fornecer dados de clima em tempo real consumidos pelo frontend Angular. Integra com a [OpenWeather API](https://openweathermap.org/api) para fornecer informações como temperatura, umidade, sensação térmica e clima atual de cidades.Feita principalmente para proteger a API KEY do OpenWeather.

---

## Funcionalidades

- Buscar cidades por nome.  
- Consultar clima atual por latitude e longitude.  
- Suporte a unidades métricas (`metric`) e imperiais (`imperial`).  

---

## Endpoints

1. **Buscar coordenadas**:  
GET /api/weather/coordinates?city={cidade desejada}

Retorna uma lista de cidades que correspondem ao nome informado, por exemplo:
```json
{
    "cities": [
        {
            "name": "São Paulo",
            "state": "São Paulo",
            "lat": -23.5506507,
            "lon": -46.6333824
        },
        {
            "name": "Sao Paulo",
            "state": "Rio Grande do Sul",
            "lat": -29.1298857,
            "lon": -51.9879887
        },
        {
            "name": "São Paulo",
            "state": "Minas Gerais",
            "lat": -20.060231950000002,
            "lon": -42.848429026453715
        },
        {
            "name": "São Paulo",
            "state": "Bahia",
            "lat": -14.5309095,
            "lon": -40.3770736
        },
        {
            "name": "São Paulo",
            "state": "Bahia",
            "lat": -10.1077552,
            "lon": -39.495388
        }
    ]
}
```
---
1. **Buscar coordenadas**:  
GET /api/weather/currentWeather?lat={latitude do local desejado}&lon={longitude do local desejado}&units={unidade métrica desejada}

Retorna as informações necessárias que o frontend precisa de acordo com a latitude, longitude e unidade metrica informadas, por exemplo:
```json
 {
    "weather": [
        {
            "main": "Clouds",
            "description": "nublado",
            "icon": "04n"
        }
    ],
    "main": {
        "temp": 16.69,
        "feels_like": 16.63,
        "humidity": 85
    }
}
```
---
## Como rodar

1. Clone o repositório:  
```bash
git clone https://github.com/seu-usuario/clima-agora-api.git
```
Configure a variável de ambiente com sua API Key do OpenWeather:

```bash
Copiar código
setx OPENWEATHER_API_KEY "SUA_CHAVE_AQUI" # Windows
export OPENWEATHER_API_KEY="SUA_CHAVE_AQUI" # Linux/macOS
```
Execute o projeto:

```bash
dotnet run
```
Acesse os endpoints em:

```bash
{seu local host}/api/weather
```
