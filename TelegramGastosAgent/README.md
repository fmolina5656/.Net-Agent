# Agente de Gastos Personales para Telegram

Agente inteligente que gestiona gastos personales a partir de fotos de tickets y facturas usando .NET y Microsoft.Extensions.AI con GPT-4o.

## Características

- **Procesamiento de tickets con visión**: Envía una foto de ticket y el agente extrae automáticamente: monto, comercio, fecha, items y categoría
- **Categorización inteligente**: Infiere la categoría del gasto basándose en el comercio y los productos
- **Consultas en lenguaje natural**: Pregunta "¿en qué gasté esta semana?" y el agente razona qué herramienta usar
- **Resúmenes por categoría**: Obtén análisis de tus gastos por período con porcentajes
- **Búsqueda flexible**: Busca gastos por comercio, items o categoría

## Stack Técnico

- .NET 9
- Microsoft.Extensions.AI (function calling)
- Microsoft.Extensions.AI.OpenAI (visión con GPT-4o)
- Telegram.Bot
- JSON local para persistencia

## Configuración

### 1. Crear un bot de Telegram

1. Habla con [@BotFather](https://t.me/botfather) en Telegram
2. Envía `/newbot` y sigue las instrucciones
3. Guarda el token que te proporciona

### 2. Obtener API Key de OpenAI

1. Ve a [platform.openai.com](https://platform.openai.com/)
2. Crea una API key en tu cuenta
3. Asegúrate de tener créditos disponibles

### 3. Configurar el proyecto

Edita `appsettings.json`:

```json
{
  "Telegram": {
    "BotToken": "TU_TOKEN_DE_TELEGRAM_AQUI"
  },
  "OpenAI": {
    "ApiKey": "TU_API_KEY_DE_OPENAI_AQUI",
    "Model": "gpt-4o"
  },
  "Data": {
    "GastosFilePath": "Data/gastos.json"
  }
}
```

### 4. Ejecutar

```bash
cd TelegramGastosAgent
dotnet restore
dotnet run
```

## Uso

### Guardar un gasto

1. Envía una foto de ticket por Telegram
2. El agente analiza y extrae los datos
3. Te pide confirmación
4. Responde "sí" o "ok" para guardar

**Ejemplo:**
```
Usuario: [envía foto de ticket de Carrefour]
Agente: "Vi un ticket de Carrefour del 14/06 por $23.500.
         Items: leche, pan, queso.
         Categoría: Supermercado.
         ¿Lo guardo?"
Usuario: "Sí"
Agente: "Gasto guardado ✓"
```

### Consultar gastos

- "¿En qué gasté esta semana?"
- "¿Cuánto llevo en supermercado este mes?"
- "Muéstrame los gastos de delivery"
- "Busca gastos de farmacia"
- "Resumen del mes"

## Categorías disponibles

- Supermercado
- Delivery
- Transporte
- Salud
- Entretenimiento
- Servicios
- Otros

## Estructura del proyecto

```
TelegramGastosAgent/
├── Data/
│   └── gastos.json              # Persistencia de gastos
├── Models/
│   ├── Gasto.cs                 # Modelo principal
│   ├── ResumenGastos.cs         # Modelo de resúmenes
│   ├── TicketData.cs            # Datos extraídos de tickets
│   └── Categorias.cs            # Categorías disponibles
├── Services/
│   └── GastosRepository.cs      # Repositorio JSON
├── Tools/
│   ├── ProcesarTicketTool.cs    # Extrae datos con visión
│   ├── GuardarGastoTool.cs      # Persiste gastos
│   ├── ListarGastosTool.cs      # Lista gastos filtrados
│   ├── ResumenGastosTool.cs     # Resúmenes por categoría
│   └── BuscarGastoTool.cs       # Búsqueda de gastos
├── Program.cs                    # Punto de entrada
└── appsettings.json             # Configuración
```

## Diferencia Bot vs Agente

### Bot tradicional
- Comandos fijos: `/guardar`, `/listar`, `/resumen`
- Sin comprensión de lenguaje natural
- Múltiples pasos manuales para guardar un gasto
- No puede procesar imágenes

### Agente con IA
- Entiende lenguaje natural: "¿en qué gasté?"
- Razona qué herramienta usar
- Procesa tickets automáticamente con visión
- Infiere categorías inteligentemente
- Conversación fluida

## Demo para conferencia (25 min)

### Guion sugerido

1. **Intro (2 min)**: Mostrar bot tradicional vs agente
2. **Setup (3 min)**: Explicar arquitectura y Microsoft.Extensions.AI
3. **Demo live (15 min)**:
   - Enviar foto de ticket de supermercado → se guarda
   - Enviar foto de farmacia → se guarda
   - "¿En qué gasté esta semana?" → resumen
   - "¿Cuánto en salud?" → consulta específica
   - Mostrar el código de las tools
4. **Conclusión (5 min)**: Ventajas del patrón de agente

### Tips para la demo

- Prepara 3-4 fotos de tickets reales de antemano
- Ten el código abierto en VS Code
- Muestra el JSON de gastos.json actualizándose en vivo
- Explica cómo el agente decide qué tool usar

## Mejoras posibles (post-demo)

- [ ] Base de datos real (SQLite, PostgreSQL)
- [ ] Exportar a Excel/PDF
- [ ] Gráficos de gastos
- [ ] Límites de presupuesto con alertas
- [ ] Reconocimiento de productos con precios unitarios
- [ ] Multi-usuario con autenticación

## Licencia

MIT - Proyecto demo para conferencias
