# Guía de Instalación - TwitchBotAnalytics

## Requisitos del sistema

### Software necesario
- **.NET 8.0 SDK** o superior
- **MongoDB Community Server** 6.0 o superior
- **Visual Studio 2022** o Visual Studio Code
- **Git** para clonar el repositorio

### Especificaciones mínimas
- RAM: 8 GB (recomendado 16 GB para datasets grandes)
- Almacenamiento: 10 GB libres
- CPU: Procesador de 64 bits
- SO: Windows 10/11, macOS, o Linux

## Instalación paso a paso

### 1. Clonar el repositorio

```bash
git clone https://github.com/decagraff/TwitchBotAnalytics.git
cd TwitchBotAnalytics
```

### 2. Instalar MongoDB

#### Windows
1. Descargar MongoDB Community Server desde [mongodb.com](https://www.mongodb.com/try/download/community)
2. Ejecutar el instalador y seguir las instrucciones
3. Instalar MongoDB Compass (GUI recomendado)
4. Iniciar el servicio MongoDB

#### macOS
```bash
brew tap mongodb/brew
brew install mongodb-community
brew services start mongodb/brew/mongodb-community
```

#### Linux (Ubuntu/Debian)
```bash
wget -qO - https://www.mongodb.org/static/pgp/server-6.0.asc | sudo apt-key add -
echo "deb [ arch=amd64,arm64 ] https://repo.mongodb.org/apt/ubuntu focal/mongodb-org/6.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-6.0.list
sudo apt-get update
sudo apt-get install -y mongodb-org
sudo systemctl start mongod
```

### 3. Configurar la base de datos

#### 3.1 Crear la base de datos
```bash
# Abrir MongoDB Shell
mongosh

# Crear base de datos
use twitch_bot_analytics

# Verificar creación
show dbs
```

#### 3.2 Importar datos simulados

**Opción A: Generar datos con el script incluido**
```bash
cd TwitchBotAnalytics
dotnet run --project DataGenerator
```

**Opción B: Importar datos manualmente**
```bash
# Si tienes archivos CSV preparados
mongoimport --db twitch_bot_analytics --collection chat_messages --type csv --headerline --file chat_messages.csv
mongoimport --db twitch_bot_analytics --collection bot_commands --type csv --headerline --file bot_commands.csv
mongoimport --db twitch_bot_analytics --collection stream_sessions --type csv --headerline --file stream_sessions.csv
mongoimport --db twitch_bot_analytics --collection user_activity --type csv --headerline --file user_activity.csv
```

#### 3.3 Crear índices optimizados
```javascript
// Ejecutar en MongoDB Shell
use twitch_bot_analytics

// Índices para chat_messages
db.chat_messages.createIndex({"channel_id": 1, "timestamp": 1})
db.chat_messages.createIndex({"username": 1})
db.chat_messages.createIndex({"timestamp": 1})

// Índices para bot_commands
db.bot_commands.createIndex({"channel_id": 1, "command_name": 1})
db.bot_commands.createIndex({"command_name": 1})
db.bot_commands.createIndex({"timestamp": 1})

// Índices para stream_sessions
db.stream_sessions.createIndex({"channel_id": 1})
db.stream_sessions.createIndex({"game_category": 1})
db.stream_sessions.createIndex({"start_time": 1})

// Índices para user_activity
db.user_activity.createIndex({"username": 1})
db.user_activity.createIndex({"channel_id": 1})
```

### 4. Configurar la aplicación

#### 4.1 Restaurar paquetes NuGet
```bash
cd TwitchBotAnalytics
dotnet restore
```

#### 4.2 Configurar cadena de conexión
Crear/editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MongoDB": "mongodb://localhost:27017"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### 4.3 Para conexión remota o con autenticación:
```json
{
  "ConnectionStrings": {
    "MongoDB": "mongodb://username:password@localhost:27017/twitch_bot_analytics"
  }
}
```

### 5. Ejecutar la aplicación

#### 5.1 Desde Visual Studio
1. Abrir `TwitchBotAnalytics.sln`
2. Establecer como proyecto de inicio
3. Presionar F5 o click en "Start Debugging"

#### 5.2 Desde línea de comandos
```bash
cd TwitchBotAnalytics
dotnet run
```

#### 5.3 Acceder a la aplicación
- URL local: `https://localhost:7064`
- Dashboard: `https://localhost:7064/dashboard`

## Verificación de instalación

### 1. Verificar MongoDB
```bash
# Verificar que MongoDB esté corriendo
mongosh --eval "db.runCommand({connectionStatus : 1})"

# Verificar datos importados
mongosh twitch_bot_analytics --eval "db.chat_messages.countDocuments()"
```

### 2. Verificar aplicación
1. Acceder a `https://localhost:7064/dashboard`
2. Verificar que aparezcan métricas en las cards superiores
3. Comprobar que los gráficos se cargan correctamente
4. Probar navegación entre páginas (Channels, Commands, Users, Games)

## Solución de problemas comunes

### Error: "MongoDB connection failed"
```bash
# Verificar estado del servicio
sudo systemctl status mongod  # Linux
brew services list | grep mongodb  # macOS
```

### Error: "No data found"
```bash
# Verificar colecciones
mongosh twitch_bot_analytics --eval "show collections"
mongosh twitch_bot_analytics --eval "db.chat_messages.findOne()"
```

### Error de compilación .NET
```bash
# Limpiar y reconstruir
dotnet clean
dotnet restore
dotnet build
```

### Rendimiento lento
1. Verificar que los índices estén creados
2. Monitorear uso de memoria de MongoDB
3. Reducir el volumen de datos para testing

## Configuración de desarrollo

### Variables de entorno recomendadas
```bash
export DOTNET_ENVIRONMENT=Development
export ASPNETCORE_URLS=https://localhost:7064;http://localhost:5064
```

### Herramientas opcionales
- **MongoDB Compass**: GUI para MongoDB
- **Postman**: Para testing de API endpoints
- **Performance Profiler**: Para optimización de consultas

## Configuración de producción

### Consideraciones de seguridad
1. Configurar autenticación en MongoDB
2. Usar HTTPS con certificados válidos
3. Configurar firewall para MongoDB (puerto 27017)
4. Usar variables de entorno para secrets

### Optimización de rendimiento
1. Configurar sharding para datasets masivos
2. Implementar caching con Redis
3. Configurar connection pooling
4. Monitorear métricas de MongoDB

## Soporte

Si encuentras problemas durante la instalación:

1. Revisar logs de la aplicación y MongoDB
2. Verificar que todas las dependencias estén instaladas
3. Consultar la [documentación técnica](docs/README.md)
4. Crear un issue en GitHub con detalles del error

## Próximos pasos

Después de la instalación exitosa:
1. Revisar la [documentación de KPI](docs/KPI_DOCUMENTATION.md)
2. Explorar los endpoints de [API](docs/API_DOCUMENTATION.md)
3. Personalizar el dashboard según tus necesidades