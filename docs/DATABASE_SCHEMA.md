# Database Schema - MongoDB Collections

## Arquitectura de Base de Datos

### Información General
- **Base de datos:** `twitch_bot_analytics`
- **Motor:** MongoDB 6.0+
- **Total de colecciones:** 4 principales
- **Volumen total:** 3,175,000 documentos
- **Estrategia de indexación:** Índices compuestos optimizados

### Principios de Diseño
- Esquema flexible para datos de streaming variables
- Indexación estratégica para consultas de agregación
- Particionamiento temporal para escalabilidad
- Desnormalización controlada para performance

---

## Colección 1: chat_messages

### Descripción
Almacena todos los mensajes de chat procesados por el bot, incluyendo metadatos de contexto y engagement.

### Schema
```javascript
{
  _id: ObjectId("..."),
  message_id: String,      // Identificador único del mensaje
  channel_id: String,      // Canal donde se envió el mensaje
  username: String,        // Usuario que envió el mensaje
  message: String,         // Contenido del mensaje
  timestamp: String,       // Timestamp en formato "YYYY-MM-DD HH:mm:ss"
  viewer_count: Number,    // Número de espectadores en ese momento
  user_type: String,       // Tipo: "viewer", "subscriber", "moderator"
  emotes_used: Number      // Cantidad de emotes utilizados
}
```

### Modelo C# Correspondiente
```csharp
public class ChatMessage
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("message_id")]
    public string MessageId { get; set; } = string.Empty;
    
    [BsonElement("channel_id")]
    public string ChannelId { get; set; } = string.Empty;
    
    [BsonElement("username")]
    public string Username { get; set; } = string.Empty;
    
    [BsonElement("message")]
    public string Message { get; set; } = string.Empty;
    
    [BsonElement("timestamp")]
    public string Timestamp { get; set; } = string.Empty;
    
    [BsonElement("viewer_count")]
    public int ViewerCount { get; set; }
    
    [BsonElement("user_type")]
    public string UserType { get; set; } = string.Empty;
    
    [BsonElement("emotes_used")]
    public int EmotesUsed { get; set; }
}
```

### Estadísticas
- **Documentos:** 2,000,000
- **Tamaño promedio:** ~150 bytes por documento
- **Volumen total:** ~300 MB
- **Crecimiento:** ~10K documentos/hora en producción

### Índices
```javascript
// Índice principal para consultas por canal y tiempo
db.chat_messages.createIndex({"channel_id": 1, "timestamp": 1})

// Índice para consultas por usuario
db.chat_messages.createIndex({"username": 1})

// Índice para análisis temporal
db.chat_messages.createIndex({"timestamp": 1})

// Índice para análisis por tipo de usuario
db.chat_messages.createIndex({"user_type": 1, "channel_id": 1})
```

### Casos de Uso
- Análisis de engagement por canal
- Identificación de horarios pico
- Análisis de actividad por tipo de usuario
- Detección de tendencias temporales

---

## Colección 2: bot_commands

### Descripción
Registra todas las ejecuciones de comandos del bot, incluyendo métricas de performance y éxito.

### Schema
```javascript
{
  _id: ObjectId("..."),
  command_id: String,        // Identificador único del comando
  channel_id: String,        // Canal donde se ejecutó
  username: String,          // Usuario que ejecutó el comando
  command_name: String,      // Nombre del comando (ej: "!sr", "!uptime")
  parameters: String,        // Parámetros del comando
  timestamp: String,         // Timestamp de ejecución
  response_time_ms: Number,  // Tiempo de respuesta en milisegundos
  success: Boolean           // Si el comando se ejecutó exitosamente
}
```

### Modelo C# Correspondiente
```csharp
public class BotCommand
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("command_id")]
    public string CommandId { get; set; } = string.Empty;
    
    [BsonElement("channel_id")]
    public string ChannelId { get; set; } = string.Empty;
    
    [BsonElement("username")]
    public string Username { get; set; } = string.Empty;
    
    [BsonElement("command_name")]
    public string CommandName { get; set; } = string.Empty;
    
    [BsonElement("parameters")]
    public string Parameters { get; set; } = string.Empty;
    
    [BsonElement("timestamp")]
    public string Timestamp { get; set; } = string.Empty;
    
    [BsonElement("response_time_ms")]
    public int ResponseTimeMs { get; set; }
    
    [BsonElement("success")]
    public bool Success { get; set; }
}
```

### Estadísticas
- **Documentos:** 800,000
- **Tamaño promedio:** ~180 bytes por documento
- **Volumen total:** ~144 MB
- **Comandos únicos:** ~35 comandos diferentes

### Índices
```javascript
// Índice para análisis de comandos por canal
db.bot_commands.createIndex({"channel_id": 1, "command_name": 1})

// Índice para análisis de performance de comandos
db.bot_commands.createIndex({"command_name": 1, "success": 1})

// Índice temporal para análisis de tendencias
db.bot_commands.createIndex({"timestamp": 1})

// Índice para análisis de usuarios activos
db.bot_commands.createIndex({"username": 1})
```

### Casos de Uso
- Análisis de popularidad de comandos
- Métricas de performance del bot
- Detección de comandos problemáticos
- Análisis de uso por canal

---

## Colección 3: stream_sessions

### Descripción
Almacena información de sesiones de streaming, incluyendo métricas de audiencia y metadatos de contenido.

### Schema
```javascript
{
  _id: ObjectId("..."),
  session_id: String,        // Identificador único de la sesión
  channel_id: String,        // Canal del streamer
  streamer_name: String,     // Nombre del streamer
  start_time: String,        // Hora de inicio del stream
  end_time: String,          // Hora de fin del stream
  peak_viewers: Number,      // Máximo de espectadores simultáneos
  avg_viewers: Number,       // Promedio de espectadores
  game_category: String,     // Categoría del juego transmitido
  total_messages: Number     // Total de mensajes durante el stream
}
```

### Modelo C# Correspondiente
```csharp
public class StreamSession
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("session_id")]
    public string SessionId { get; set; } = string.Empty;
    
    [BsonElement("channel_id")]
    public string ChannelId { get; set; } = string.Empty;
    
    [BsonElement("streamer_name")]
    public string StreamerName { get; set; } = string.Empty;
    
    [BsonElement("start_time")]
    public string StartTime { get; set; } = string.Empty;
    
    [BsonElement("end_time")]
    public string EndTime { get; set; } = string.Empty;
    
    [BsonElement("peak_viewers")]
    public int PeakViewers { get; set; }
    
    [BsonElement("avg_viewers")]
    public int AvgViewers { get; set; }
    
    [BsonElement("game_category")]
    public string GameCategory { get; set; } = string.Empty;
    
    [BsonElement("total_messages")]
    public int TotalMessages { get; set; }
}
```

### Estadísticas
- **Documentos:** 75,000
- **Tamaño promedio:** ~200 bytes por documento
- **Volumen total:** ~15 MB
- **Categorías de juegos:** ~19 categorías diferentes

### Índices
```javascript
// Índice por canal para análisis específico
db.stream_sessions.createIndex({"channel_id": 1})

// Índice por categoría de juego
db.stream_sessions.createIndex({"game_category": 1})

// Índice temporal para análisis de tendencias
db.stream_sessions.createIndex({"start_time": 1})

// Índice compuesto para análisis de performance
db.stream_sessions.createIndex({"game_category": 1, "peak_viewers": -1})
```

### Casos de Uso
- Análisis de popularidad por juego
- Métricas de duración de streams
- Correlación viewers vs engagement
- Análisis de performance por streamer

---

## Colección 4: user_activity

### Descripción
Rastrea la actividad y comportamiento de usuarios individuales across canales y tiempo.

### Schema
```javascript
{
  _id: ObjectId("..."),
  user_id: String,           // Identificador único del usuario
  channel_id: String,        // Canal principal del usuario
  username: String,          // Nombre del usuario
  total_messages: Number,    // Total de mensajes enviados
  first_seen: String,        // Primera vez visto en el sistema
  last_seen: String,         // Última actividad registrada
  is_subscriber: Boolean,    // Si es suscriptor del canal
  is_moderator: Boolean,     // Si es moderador del canal
  follow_date: String        // Fecha en que siguió al canal
}
```

### Modelo C# Correspondiente
```csharp
public class UserActivity
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("user_id")]
    public string UserId { get; set; } = string.Empty;
    
    [BsonElement("channel_id")]
    public string ChannelId { get; set; } = string.Empty;
    
    [BsonElement("username")]
    public string Username { get; set; } = string.Empty;
    
    [BsonElement("total_messages")]
    public int TotalMessages { get; set; }
    
    [BsonElement("first_seen")]
    public string FirstSeen { get; set; } = string.Empty;
    
    [BsonElement("last_seen")]
    public string LastSeen { get; set; } = string.Empty;
    
    [BsonElement("is_subscriber")]
    public bool IsSubscriber { get; set; }
    
    [BsonElement("is_moderator")]
    public bool IsModerator { get; set; }
    
    [BsonElement("follow_date")]
    public string FollowDate { get; set; } = string.Empty;
}
```

### Estadísticas
- **Documentos:** 300,000
- **Tamaño promedio:** ~160 bytes por documento
- **Volumen total:** ~48 MB
- **Usuarios únicos:** 50,000 usuarios activos

### Índices
```javascript
// Índice principal por usuario
db.user_activity.createIndex({"username": 1})

// Índice por canal para análisis específico
db.user_activity.createIndex({"channel_id": 1})

// Índice por actividad para ranking
db.user_activity.createIndex({"total_messages": -1})

// Índice por estado de suscripción
db.user_activity.createIndex({"is_subscriber": 1, "channel_id": 1})
```

### Casos de Uso
- Identificación de usuarios VIP
- Análisis de retention de usuarios
- Segmentación por nivel de actividad
- Análisis de crecimiento de comunidad

---

## Relaciones entre Colecciones

### Modelo de Datos Desnormalizado
MongoDB utiliza un enfoque desnormalizado para optimizar performance de consultas:

```
chat_messages.channel_id → Múltiples documentos por canal
bot_commands.channel_id → Múltiples comandos por canal  
stream_sessions.channel_id → Múltiples sesiones por canal
user_activity.channel_id → Múltiples usuarios por canal

chat_messages.username → user_activity.username
bot_commands.username → user_activity.username
```

### Agregaciones Cross-Collection
```javascript
// Ejemplo: Análisis completo de un canal
db.chat_messages.aggregate([
  { $match: { channel_id: "streamer_001" } },
  { $lookup: {
      from: "stream_sessions",
      localField: "channel_id", 
      foreignField: "channel_id",
      as: "sessions"
  }}
])
```

---

## Estrategias de Optimización

### Particionamiento
```javascript
// Sharding por canal para distribución de carga
sh.shardCollection("twitch_bot_analytics.chat_messages", {"channel_id": 1})
sh.shardCollection("twitch_bot_analytics.bot_commands", {"channel_id": 1})
```

### Compresión
```javascript
// Configuración de compresión para reducir storage
db.runCommand({
  collMod: "chat_messages",
  storageEngine: {
    wiredTiger: {
      configString: "block_compressor=zstd"
    }
  }
})
```

### TTL (Time To Live)
```javascript
// Auto-eliminación de datos antiguos (opcional)
db.chat_messages.createIndex(
  {"timestamp": 1}, 
  {expireAfterSeconds: 31536000} // 1 año
)
```

---

## Monitoreo y Mantenimiento

### Métricas de Performance
```javascript
// Estadísticas de colección
db.chat_messages.stats()

// Análisis de índices
db.chat_messages.getIndexes()

// Profile de consultas lentas
db.setProfilingLevel(2, {slowms: 1000})
```

### Scripts de Mantenimiento
```javascript
// Compactación de colecciones
db.runCommand({compact: "chat_messages"})

// Rebuild de índices
db.chat_messages.reIndex()

// Análisis de fragmentación
db.runCommand({collStats: "chat_messages", indexDetails: true})
```

---

## Consideraciones de Escalabilidad

### Proyecciones de Crecimiento
- **6 meses:** 6M+ documentos total
- **1 año:** 12M+ documentos total
- **Storage requerido:** ~2GB (sin compresión)

### Estrategias de Scaling
1. **Sharding horizontal** por canal_id
2. **Replica sets** para alta disponibilidad  
3. **Read preferences** para distribución de carga
4. **Índices parciales** para datasets específicos

### Configuración de Producción
```javascript
// Configuración recomendada para producción
{
  "replication": {
    "replSetName": "twitchbot-replica"
  },
  "sharding": {
    "clusterRole": "shardsvr"
  },
  "storage": {
    "wiredTiger": {
      "engineConfig": {
        "cacheSizeGB": 4
      }
    }
  }
}
```

---

*Documentación actualizada: 2025*
*Versión del schema: 1.0*