# API Documentation - TwitchBotAnalytics

## API Overview

TwitchBotAnalytics expone endpoints REST para acceder a los datos de análisis y KPI. La API está construida con ASP.NET Core 8.0 y proporciona acceso programático a todas las funcionalidades del dashboard.

### Base URL
```
https://localhost:7064/api
```

### Authentication
La API actualmente no requiere autenticación para facilitar el desarrollo y testing académico.

---

## Endpoints Disponibles

### 1. Analytics Controller

#### GET /api/analytics/channels
Obtiene información de los canales con mejor engagement.

**Response:**
```json
[
  {
    "channelId": "streamer_001",
    "totalMessages": 25847,
    "uniqueUsersCount": 1245,
    "avgViewers": 687,
    "engagementRate": 1.81
  }
]
```

**Código de ejemplo C#:**
```csharp
[HttpGet("channels")]
public async Task<IActionResult> GetChannels()
{
    var channels = await _kpiService.GetTopChannelsByEngagementAsync();
    return Ok(channels);
}
```

---

#### GET /api/analytics/hourly-activity
Obtiene datos de actividad por hora del día.

**Response:**
```json
[
  {
    "hour": 14,
    "messageCount": 5234,
    "avgViewers": 892,
    "channelCount": 45
  }
]
```

---

#### GET /api/analytics/commands
Obtiene estadísticas de comandos del bot.

**Response:**
```json
[
  {
    "command": "!sr",
    "usageCount": 15678,
    "successRate": 94.2,
    "avgResponseTime": 245,
    "userCount": 3421
  }
]
```

---

#### GET /api/analytics/search-users/{term}
Busca usuarios por término de búsqueda.

**Parameters:**
- `term` (string): Término de búsqueda para username

**Response:**
```json
[
  {
    "username": "user_001234",
    "channelId": "streamer_042",
    "totalMessages": 156,
    "isSubscriber": true,
    "isModerator": false
  }
]
```

---

#### GET /api/analytics/user-detail/{username}
Obtiene detalles completos de un usuario específico.

**Parameters:**
- `username` (string): Nombre del usuario

**Response:**
```json
{
  "username": "user_001234",
  "channelId": "streamer_042",
  "totalMessages": 156,
  "daysActive": 23.5,
  "messagesPerDay": 6.6,
  "isSubscriber": true,
  "isModerator": false,
  "engagementLevel": "Medium"
}
```

---

#### GET /api/analytics/connection-status
Verifica el estado de conexión con MongoDB y estadísticas del sistema.

**Response:**
```json
{
  "connection_success": true,
  "chat_messages_count": 2000000,
  "bot_commands_count": 800000,
  "sample_chat_fields": ["_id", "message_id", "channel_id", "username"],
  "sample_command_fields": ["_id", "command_id", "channel_id", "command_name"]
}
```

---

## Modelos de Datos

### ChannelEngagementKpi
```csharp
public class ChannelEngagementKpi
{
    public string ChannelId { get; set; }
    public int TotalMessages { get; set; }
    public int UniqueUsersCount { get; set; }
    public int AvgViewers { get; set; }
    public double EngagementRate { get; set; }
}
```

### CommandUsageKpi
```csharp
public class CommandUsageKpi
{
    public string Command { get; set; }
    public int UsageCount { get; set; }
    public double SuccessRate { get; set; }
    public int AvgResponseTime { get; set; }
    public int UserCount { get; set; }
}
```

### HourlyActivityKpi
```csharp
public class HourlyActivityKpi
{
    public int Hour { get; set; }
    public int MessageCount { get; set; }
    public int AvgViewers { get; set; }
    public int ChannelCount { get; set; }
}
```

### UserSearchResult
```csharp
public class UserSearchResult
{
    public string Username { get; set; }
    public string ChannelId { get; set; }
    public int TotalMessages { get; set; }
    public bool IsSubscriber { get; set; }
    public bool IsModerator { get; set; }
}
```

### UserDetailKpi
```csharp
public class UserDetailKpi
{
    public string Username { get; set; }
    public string ChannelId { get; set; }
    public int TotalMessages { get; set; }
    public double DaysActive { get; set; }
    public double MessagesPerDay { get; set; }
    public bool IsSubscriber { get; set; }
    public bool IsModerator { get; set; }
    public string EngagementLevel { get; set; }
}
```

---

## Error Handling

### Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 | OK - Respuesta exitosa |
| 404 | Not Found - Recurso no encontrado |
| 500 | Internal Server Error - Error del servidor |

### Formato de Errores
```json
{
  "error": "User 'nonexistent_user' not found",
  "timestamp": "2025-01-15T10:30:00Z",
  "path": "/api/analytics/user-detail/nonexistent_user"
}
```

---

## Rate Limiting

La API actualmente no implementa rate limiting, pero para uso en producción se recomienda:
- 100 requests por minuto por IP
- 1000 requests por hora por IP

---

## Ejemplos de Uso

### JavaScript/Fetch
```javascript
// Obtener canales top
async function getTopChannels() {
    const response = await fetch('/api/analytics/channels');
    const channels = await response.json();
    console.log(channels);
}

// Buscar usuario
async function searchUser(username) {
    const response = await fetch(`/api/analytics/search-users/${username}`);
    const users = await response.json();
    return users;
}
```

### C# HttpClient
```csharp
using var client = new HttpClient();
client.BaseAddress = new Uri("https://localhost:7064");

// Obtener comandos
var response = await client.GetAsync("/api/analytics/commands");
var commands = await response.Content.ReadFromJsonAsync<List<CommandUsageKpi>>();

// Buscar usuario
var userResponse = await client.GetAsync("/api/analytics/search-users/user123");
var users = await userResponse.Content.ReadFromJsonAsync<List<UserSearchResult>>();
```

### Python requests
```python
import requests

base_url = "https://localhost:7064/api/analytics"

# Obtener actividad por hora
response = requests.get(f"{base_url}/hourly-activity")
hourly_data = response.json()

# Obtener detalles de usuario
user_response = requests.get(f"{base_url}/user-detail/user123")
user_details = user_response.json()
```

### PowerShell
```powershell
# Obtener canales
$channels = Invoke-RestMethod -Uri "https://localhost:7064/api/analytics/channels" -Method GET

# Obtener estado de conexión
$status = Invoke-RestMethod -Uri "https://localhost:7064/api/analytics/connection-status" -Method GET
```

---

## Performance y Optimización

### Métricas de Rendimiento
- **Tiempo de respuesta promedio:** <500ms
- **Throughput:** 100+ requests/segundo
- **Concurrencia:** Hasta 50 usuarios simultáneos

### Mejores Prácticas
1. **Caching:** Implementar cache en cliente para datos que no cambian frecuentemente
2. **Pagination:** Para endpoints que retornan muchos resultados
3. **Filtering:** Usar parámetros de filtro cuando sea posible
4. **Compression:** Habilitar gzip en respuestas

### Headers Recomendados
```http
Accept: application/json
Content-Type: application/json
Accept-Encoding: gzip, deflate
```

---

## Extensiones Futuras

### Endpoints Planeados
- `GET /api/analytics/games` - Análisis por categoría de juego
- `GET /api/analytics/trends` - Análisis de tendencias temporales
- `POST /api/analytics/custom-query` - Consultas personalizadas
- `GET /api/analytics/export` - Exportación de datos

### Funcionalidades Futuras
- Autenticación JWT
- Rate limiting por usuario
- WebSocket para datos en tiempo real
- GraphQL endpoint
- Versionado de API (v2, v3)

---

## Testing

### Endpoints de Test
```http
GET /api/analytics/connection-status
```
Verifica que la API y MongoDB estén funcionando correctamente.

### Datos de Prueba
Para testing, usar estos usernames que existen en el dataset:
- `user_000123`
- `user_001234`  
- `user_002345`

Canales de prueba:
- `streamer_001`
- `streamer_042`
- `streamer_099`

---

## Documentación Swagger

La documentación interactiva Swagger está disponible en:
```
https://localhost:7064/swagger
```

---

## Contribución

Para agregar nuevos endpoints:
1. Crear método en `AnalyticsController`
2. Agregar modelo de response si es necesario
3. Actualizar esta documentación
4. Agregar tests unitarios

---

*API Documentation actualizada: 2025*
*Versión: 1.0*