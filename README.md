# 🤖 Telegram Gastos Agent

<div align="center">

**Bot inteligente de Telegram para gestión de gastos personales con IA**

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![OpenAI](https://img.shields.io/badge/OpenAI-GPT--4o-412991?logo=openai)
![Telegram](https://img.shields.io/badge/Telegram-Bot-26A5E4?logo=telegram)
![License](https://img.shields.io/badge/license-MIT-green)

[Características](#-características) •
[Demo](#-demo) •
[Instalación](#-instalación-rápida) •
[Uso](#-uso) •
[Documentación](#-documentación)

</div>

---

## 📖 Sobre el Proyecto

**Telegram Gastos Agent** es un asistente inteligente que te ayuda a gestionar tus gastos personales mediante conversación natural. A diferencia de los bots tradicionales con comandos fijos, este agente utiliza **razonamiento con IA** para entender lo que necesitas y ejecutar las acciones apropiadas.

### ¿Qué lo hace especial?

- 📸 **Procesa fotos de tickets** con GPT-4o Vision
- 💬 **Conversación 100% natural** - sin comandos `/`
- 📊 **Genera gráficos automáticamente** cuando tiene sentido
- 🧠 **Analiza tus hábitos** y sugiere mejoras
- 🎯 **Se adapta a ti** - no tú a él

---

## ✨ Características

### 🔍 Procesamiento Inteligente de Tickets
Envía una foto de tu ticket de compra y el bot automáticamente:
- Extrae el monto total
- Identifica el comercio
- Lista los items comprados
- Infiere la categoría (Supermercado, Delivery, etc.)
- Te pide confirmación con botones

### 💬 Conversación Natural
Pregunta como lo harías normalmente:

```
Tú: "¿Cuánto gasté esta semana?"
Bot: [Muestra resumen + gráfico automático]

Tú: "Busca todos los gastos de farmacia"
Bot: [Lista con detalles]

Tú: "Dame consejos para ahorrar"
Bot: [Análisis personalizado con plan de acción]
```

### 📊 Visualizaciones Automáticas
El agente genera gráficos cuando detecta que ayudan a entender mejor:
- Distribución por categorías
- Filtros por período (hoy, semana, mes, año, histórico completo)
- Filtros por categoría específica

### 🧠 Análisis Financiero
Pide ayuda y el bot:
- Analiza patrones de gasto
- Identifica áreas problemáticas
- Genera recomendaciones concretas
- Estima ahorros potenciales

---

## 🎬 Demo

### Ejemplo: Procesamiento de Ticket

```
1. Envías foto del ticket de supermercado
2. Bot: "Detecté: Coto - $15.000 - 18/12/2024"
   [Botón: ✅ Guardar] [Botón: ❌ Cancelar]
3. Confirmas
4. Bot: "✅ Gasto guardado en Supermercado"
```

### Ejemplo: Consulta con Gráfico

```
Tú: "Todo lo que gasté en delivery"
Bot: "En delivery gastaste $28.500 en 5 pedidos este mes.
     📊 [Gráfico de distribución]"
```

### Ejemplo: Análisis Financiero

```
Tú: "Ayúdame con mis finanzas"
Bot: "📊 ANÁLISIS DE TUS GASTOS

     Gastas 45% en delivery - esto es alto.

     🎯 PLAN DE ACCIÓN
     1. Reducir delivery a 2 veces/semana
        💰 Ahorro estimado: $8.000/mes
     ..."
```

---

## 🚀 Instalación Rápida

### Prerequisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Cuenta de [OpenAI](https://platform.openai.com/) con API key
- Bot de Telegram (obtén el token con [@BotFather](https://t.me/botfather))

### Pasos

1. **Clona el repositorio**
   ```bash
   git clone https://github.com/tu-usuario/telegram-gastos-agent.git
   cd telegram-gastos-agent
   ```

2. **Configura las variables de entorno**

   **Windows (PowerShell):**
   ```powershell
   $env:TELEGRAM_BOT_TOKEN="tu_token_aqui"
   $env:OPENAI_API_KEY="tu_api_key_aqui"
   ```

   **Linux/macOS:**
   ```bash
   export TELEGRAM_BOT_TOKEN="tu_token_aqui"
   export OPENAI_API_KEY="tu_api_key_aqui"
   ```

   **O crea un archivo `.env`** (recomendado):
   ```env
   TELEGRAM_BOT_TOKEN=123456:ABC-DEF1234ghIkl-zyx57W2v1u123ew11
   OPENAI_API_KEY=sk-proj-...
   ```

3. **Restaura dependencias y ejecuta**
   ```bash
   cd TelegramGastosAgent
   dotnet restore
   dotnet run
   ```

4. **¡Listo!** Busca tu bot en Telegram y envía un mensaje para empezar.

---

## 💻 Uso

### Comandos Iniciales
- Inicia conversación con cualquier mensaje (ej: "Hola")
- El bot se presenta y explica cómo ayudarte

### Operaciones Comunes

| Acción | Ejemplo de mensaje |
|--------|-------------------|
| Registrar gasto con foto | [Envía foto del ticket] |
| Registrar gasto manual | "Gasté $500 en Starbucks" |
| Ver gastos | "¿Cuánto gasté esta semana?" |
| Filtrar por categoría | "Muéstrame los gastos de supermercado" |
| Ver histórico completo | "Todo lo que gasté" |
| Buscar gasto | "Busca gastos en Rappi" |
| Análisis financiero | "Dame consejos para ahorrar" |

### Categorías Disponibles
- Supermercado
- Delivery
- Transporte
- Salud
- Entretenimiento
- Servicios
- Otros

---

## 🏗️ Arquitectura

### Estructura del Proyecto

```
TelegramGastosAgent/
├── Models/
│   ├── Gasto.cs              # Modelo de datos de gasto
│   ├── TicketData.cs         # Datos extraídos de tickets
│   └── TicketPendiente.cs    # Confirmaciones pendientes
├── Services/
│   └── GastosRepository.cs   # Persistencia en JSON
├── Tools/                    # Herramientas del agente (function calling)
│   ├── ProcesarTicketTool.cs
│   ├── GuardarGastoTool.cs
│   ├── ListarGastosTool.cs
│   ├── ResumenGastosTool.cs
│   ├── BuscarGastoTool.cs
│   ├── GenerarGraficoGastosTool.cs
│   └── GenerarPlanAccionTool.cs
└── Program.cs                # Punto de entrada y lógica del bot
```

### Stack Tecnológico

| Componente | Tecnología | Versión |
|------------|-----------|---------|
| Framework | .NET | 9.0 |
| Abstracción IA | Microsoft.Extensions.AI | 9.0.1-preview |
| Modelo LLM | OpenAI GPT-4o | - |
| Bot SDK | Telegram.Bot | 18.0.0 |
| Gráficos | QuickChart.io | API |
| Persistencia | JSON | - |

### Flujo de Funcionamiento

```
Usuario → Telegram → Bot
                      ↓
            [System Prompt + Historial]
                      ↓
                   GPT-4o
                      ↓
        [Razona y decide qué tool usar]
                      ↓
              ┌───────┴───────┐
              ↓               ↓
         Tool Execution    Respuesta
              ↓               ↓
         Repository          Usuario
```

**Conceptos Clave:**

1. **Function Calling**: El LLM decide qué herramienta ejecutar según el contexto
2. **System Prompt**: Define el comportamiento y personalidad del agente
3. **Historial Conversacional**: Mantiene el contexto de la conversación
4. **Repository Pattern**: Separa lógica de negocio de persistencia

---

## 🔧 Configuración Avanzada

### Cambiar Modelo de OpenAI

En `Program.cs`, línea ~15:
```csharp
.AsChatClient("gpt-4o")  // Cambia a "gpt-4o-mini" para reducir costos
```

### Personalizar Categorías

En `GuardarGastoTool.cs`, modifica las categorías válidas:
```csharp
var categoriasValidas = new[] { "Supermercado", "Delivery", /* ... */ };
```

### Cambiar Ubicación de Datos

Al crear el repository:
```csharp
var repository = new GastosRepository("ruta/custom/gastos.json");
```

---

## 🛠️ Desarrollo

### Agregar una Nueva Tool

1. Crea un archivo en `Tools/` (ej: `ExportarExcelTool.cs`)
2. Define el método con `[Description]`:
   ```csharp
   [Description("Exporta gastos a Excel")]
   public async Task<string> ExportarExcel(string periodo)
   {
       // Tu lógica aquí
   }
   ```
3. Registra en `Program.cs`:
   ```csharp
   AIFunctionFactory.Create(exportarExcelTool.ExportarExcel)
   ```
4. Actualiza el System Prompt para que el agente sepa cuándo usarla

### Testing

```bash
dotnet test  # Cuando agregues tests
```

---

## 🐛 Troubleshooting

### El bot no responde
- ✅ Verifica que `TELEGRAM_BOT_TOKEN` esté configurado correctamente
- ✅ Revisa la consola para ver errores
- ✅ Asegúrate de que el bot esté corriendo (`dotnet run`)

### Error de OpenAI
```
Error 401: Unauthorized
```
- ✅ Verifica `OPENAI_API_KEY`
- ✅ Confirma que tu cuenta tenga créditos

### Imagen no se procesa
- ✅ GPT-4o Vision requiere un plan de pago de OpenAI
- ✅ Verifica que la imagen sea clara y legible

### Gráfico no se muestra
- ✅ QuickChart.io tiene límites gratuitos
- ✅ Revisa que la URL del gráfico sea válida en el log

---

## 📚 Documentación Adicional

- [EXPLICACION_TECNICA.md](./EXPLICACION_TECNICA.md) - Guía técnica detallada del funcionamiento interno
- [Microsoft.Extensions.AI Docs](https://learn.microsoft.com/en-us/dotnet/ai/)
- [Telegram Bot API](https://core.telegram.org/bots/api)
- [OpenAI Function Calling](https://platform.openai.com/docs/guides/function-calling)

---

## 🤝 Contribuciones

Las contribuciones son bienvenidas! Si tienes ideas para mejorar el bot:

1. Fork el proyecto
2. Crea una rama (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -m 'Agrega nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Abre un Pull Request

### Ideas para Contribuir

- [ ] Exportar a Excel/CSV
- [ ] Soporte para múltiples monedas
- [ ] Integración con APIs bancarias
- [ ] Dashboard web
- [ ] Notificaciones de presupuesto
- [ ] Soporte multiidioma
- [ ] Base de datos (PostgreSQL/SQLite)

---

## 📊 Roadmap

- **v1.0** (Actual): Funcionalidad básica con conversación natural
- **v1.1**: Exportar datos a Excel/CSV
- **v1.2**: Recordatorios automáticos
- **v2.0**: Base de datos y multi-usuario
- **v3.0**: Análisis predictivo con ML

---

## 📄 Licencia

Este proyecto está bajo la Licencia MIT. Ver [LICENSE](./LICENSE) para más detalles.

---

## 👤 Autor

**[Tu Nombre]**

- GitHub: [@tu-usuario](https://github.com/tu-usuario)
- LinkedIn: [Tu Perfil](https://linkedin.com/in/tu-perfil)
- Email: tu-email@ejemplo.com

---

## ⭐ Agradecimientos

Este proyecto fue creado como demostración de:
- **Microsoft.Extensions.AI** - Por la excelente abstracción
- **OpenAI** - Por GPT-4o y sus capacidades de visión
- **Telegram** - Por la flexible Bot API

---

## 🎤 Presentaciones

Este proyecto ha sido presentado en:
- [Nombre de Conferencia] - Diciembre 2024
- [Otro Evento] - Próximamente

---

<div align="center">

**¿Te resultó útil? Dale una ⭐ al repo!**

[⬆ Volver arriba](#-telegram-gastos-agent)

</div>
