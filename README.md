# TwitchBotAnalytics

Sistema de análisis Big Data para chatbots de Twitch desarrollado con ASP.NET Core 8.0 y MongoDB.

## 📊 Descripción

TwitchBotAnalytics es una plataforma de análisis avanzado que procesa millones de interacciones de chatbot para generar insights de engagement en streaming. El sistema utiliza tecnologías Big Data para manejar volúmenes masivos de datos que no pueden ser procesados eficientemente por bases de datos tradicionales.

### Características principales

- **Big Data Processing**: Procesamiento de 3+ millones de registros usando MongoDB aggregation pipelines
- **Análisis en tiempo real**: KPI y métricas actualizadas con consultas optimizadas (<5 segundos)
- **Dashboard interactivo**: Visualizaciones dinámicas con Chart.js y Bootstrap 5
- **Análisis granular**: Vistas detalladas por canal, comando, usuario y juego
- **Exportación de reportes**: Generación de reportes en CSV y visualización web

## 🛠️ Tecnologías

- **Backend**: ASP.NET Core 8.0, C#
- **Base de datos**: MongoDB (Big Data)
- **Frontend**: Razor Pages, Bootstrap 5, Chart.js
- **Arquitectura**: MVC con servicios especializados

## 🚀 Instalación rápida

```bash
git clone https://github.com/decagraff/TwitchBotAnalytics.git
cd TwitchBotAnalytics
```

Para instrucciones detalladas, consulta [INSTALLATION.md](INSTALLATION.md)

## 📈 KPI implementados

1. **Análisis de canales por engagement**
2. **Horarios pico de actividad**
3. **Rendimiento de comandos del bot**
4. **Popularidad por categoría de juego**
5. **Usuarios más activos**
6. **Crecimiento de usuarios por período**

## 🎯 Casos de uso

- **Streamers**: Optimizar horarios y contenido basado en datos de engagement
- **Desarrolladores de bots**: Analizar rendimiento y uso de comandos
- **Agencies**: Métricas de performance para múltiples canales
- **Investigación académica**: Análisis de comportamiento en plataformas de streaming

## 📱 Screenshots

![Dashboard Principal](assets/screenshots/dashboard.png)
*Dashboard principal con métricas generales*

![Análisis por Canal](assets/screenshots/channel-analysis.png)
*Vista detallada de análisis por canal*

## 📋 Estructura del proyecto

```
TwitchBotAnalytics/
├── Models/           # Modelos de datos y KPI
├── Services/         # Servicios de MongoDB y KPI
├── Pages/            # Razor Pages (Dashboard, Usuarios, etc.)
├── Controllers/      # API Controllers
├── wwwroot/          # Assets estáticos
└── docs/             # Documentación técnica
```

## 📚 Documentación

- **[Documentación completa](docs/README.md)**: Índice de toda la documentación
- **[Informe del proyecto](docs/PROJECT_REPORT.md)**: Documento académico completo
- **[KPI y consultas](docs/KPI_DOCUMENTATION.md)**: Documentación técnica de agregaciones MongoDB
- **[API](docs/API_DOCUMENTATION.md)**: Endpoints y controllers
- **[Base de datos](docs/DATABASE_SCHEMA.md)**: Esquema de MongoDB

## 🎓 Contexto académico

Este proyecto fue desarrollado como trabajo de investigación para el curso **Gestión de Datos Masivos** de la carrera Tecnología de la Información en CIBERTEC. Demuestra la aplicación práctica de tecnologías Big Data en el contexto del streaming y entretenimiento digital.

## 📊 Datos del proyecto

- **Volumen de datos**: 3,175,000 documentos procesados
- **Colecciones MongoDB**: 4 colecciones especializadas
- **Rendimiento**: Consultas complejas ejecutadas en <5 segundos
- **Escalabilidad**: Diseñado para manejar 10+ millones de registros

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor revisa las [guías de contribución](CONTRIBUTING.md) antes de enviar un PR.

## 📄 Licencia

Este proyecto está bajo la licencia MIT. Ver [LICENSE](LICENSE) para más detalles.

## 👨‍💻 Autor

**Anthony Chaparro Salas**  
- GitHub: [@decagraff](https://github.com/decagraff)
- Proyecto: [Decatron Bot](https://decatron.net)

## 🔗 Enlaces relacionados

- [Decatron Bot](https://decatron.net) - Chatbot en producción
- [MongoDB Aggregation](https://docs.mongodb.com/manual/aggregation/) - Documentación oficial
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/) - Framework utilizado

---

*Desarrollado como proyecto de investigación aplicada en Big Data para optimización de engagement en streaming.*