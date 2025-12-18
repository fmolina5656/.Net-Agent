using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TelegramGastosAgent.Services;
using TelegramGastosAgent.Tools;
using System.Text.Json;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var telegramToken = configuration["Telegram:BotToken"] ?? throw new Exception("Telegram token no configurado");
var openAiKey = configuration["OpenAI:ApiKey"] ?? throw new Exception("OpenAI API key no configurada");
var openAiModel = configuration["OpenAI:Model"] ?? "gpt-4o";
var gastosFilePath = configuration["Data:GastosFilePath"] ?? "Data/gastos.json";

// Inicializar servicios
var repository = new GastosRepository(gastosFilePath);

// Crear cliente de OpenAI para visión
var openAiClient = new OpenAIClient(openAiKey);
var visionChatClient = openAiClient.AsChatClient(openAiModel);

// Crear herramientas
var procesarTicketTool = new ProcesarTicketTool(visionChatClient);
var guardarGastoTool = new GuardarGastoTool(repository);
var listarGastosTool = new ListarGastosTool(repository);
var resumenGastosTool = new ResumenGastosTool(repository);
var buscarGastoTool = new BuscarGastoTool(repository);
var generarGraficoTool = new GenerarGraficoGastosTool(repository);
var generarPlanAccionTool = new GenerarPlanAccionTool(repository, visionChatClient);

// Configurar el agente con todas las herramientas
var agentChatClient = visionChatClient.AsBuilder()
    .UseFunctionInvocation()
    .Build();

// Crear el bot de Telegram
var botClient = new TelegramBotClient(telegramToken);

// Diccionario para mantener el historial de conversación por usuario
var conversationHistory = new Dictionary<long, List<ChatMessage>>();

// Diccionario para guardar rutas de imágenes temporales por usuario
var userImages = new Dictionary<long, string>();

// Diccionario para tickets pendientes de confirmación
var ticketsPendientes = new Dictionary<long, TelegramGastosAgent.Models.TicketPendiente>();

Console.WriteLine("Bot iniciado. Presiona Ctrl+C para detener.");

var cts = new CancellationTokenSource();

// Configurar el receptor de actualizaciones
var receiverOptions = new ReceiverOptions
{
    AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery }
};

botClient.StartReceiving(
    HandleUpdateAsync,
    HandlePollingErrorAsync,
    receiverOptions,
    cts.Token
);

var me = await botClient.GetMeAsync(cts.Token);
Console.WriteLine($"Bot @{me.Username} está corriendo...");

// Esperar a que se presione Ctrl+C
Console.ReadLine();
cts.Cancel();

async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken cancellationToken)
{
    try
    {
        // Manejar callbacks de botones
        if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
        {
            var callbackQuery = update.CallbackQuery;
            var chatId = callbackQuery.Message!.Chat.Id;
            var data = callbackQuery.Data;

            await bot.AnswerCallbackQueryAsync(callbackQuery.Id, cancellationToken: cancellationToken);

            if (data == "guardar_gasto" && ticketsPendientes.ContainsKey(chatId))
            {
                var ticket = ticketsPendientes[chatId];

                // Llamar a la herramienta GuardarGasto
                var resultado = await guardarGastoTool.GuardarGasto(
                    ticket.Monto,
                    ticket.Comercio,
                    ticket.Fecha,
                    ticket.Categoria,
                    ticket.Items,
                    ticket.ImagenRef
                );

                await bot.SendTextMessageAsync(chatId, resultado, cancellationToken: cancellationToken);

                // Limpiar
                ticketsPendientes.Remove(chatId);
                if (userImages.ContainsKey(chatId))
                {
                    userImages.Remove(chatId);
                }
            }
            else if (data == "cancelar_gasto")
            {
                await bot.SendTextMessageAsync(chatId, "Gasto cancelado. No se guardó nada.", cancellationToken: cancellationToken);

                ticketsPendientes.Remove(chatId);
                if (userImages.ContainsKey(chatId))
                {
                    userImages.Remove(chatId);
                }
            }

            return;
        }

        if (update.Type == UpdateType.Message && update.Message != null)
        {
            var message = update.Message;
            var chatId = message.Chat.Id;

            // Inicializar historial para este usuario si no existe
            if (!conversationHistory.ContainsKey(chatId))
            {
                conversationHistory[chatId] = new List<ChatMessage>
                {
                    new ChatMessage(ChatRole.System, $@"Eres un asistente personal de gestión de gastos y asesor financiero.
Fecha actual: {DateTime.Now:yyyy-MM-dd}

Tu trabajo es ayudar al usuario a:
1. Consultar y visualizar gastos con gráficos
2. Generar resúmenes financieros
3. Buscar gastos específicos
4. Guardar gastos manualmente
5. Analizar hábitos de gasto y generar planes de acción

IMPORTANTE:
- Las fotos de tickets se procesan automáticamente con botones de confirmación
- NO uses la herramienta ProcesarTicket, las imágenes se manejan automáticamente
- Solo usa GuardarGasto cuando el usuario te dicte un gasto manualmente (sin foto)
- Sé conciso, amigable y motivador
- Los montos deben mostrarse en formato de pesos argentinos ($X.XXX,XX)

VISUALIZACIÓN:
- Cuando el usuario pida ver gastos o resúmenes, USA SIEMPRE GenerarGrafico para mostrar un gráfico visual
- Los gráficos hacen la información más clara y visual
- GenerarGrafico acepta:
  * Período: hoy, semana, mes, año, todo (histórico completo), personalizado
  * Categoría (opcional): para filtrar por una categoría específica
- Ejemplos de uso:
  * ""Todo lo que gasté"" usa periodo=todo
  * ""Gastos de supermercado"" usa periodo=mes, categoria=Supermercado
  * ""Histórico completo"" usa periodo=todo

ANÁLISIS FINANCIERO:
- Si el usuario pide ayuda con sus finanzas, consejos, o menciona problemas de dinero, usa GenerarPlanAccion
- El plan de acción analiza sus gastos y genera recomendaciones personalizadas
- También úsalo si el usuario pregunta cómo ahorrar o mejorar sus finanzas

FECHAS:
- Si el usuario dice 'ayer', usa {DateTime.Now.AddDays(-1):yyyy-MM-dd}
- Si el usuario dice 'anteayer', usa {DateTime.Now.AddDays(-2):yyyy-MM-dd}
- Si el usuario dice 'hoy' o no especifica fecha, usa {DateTime.Now:yyyy-MM-dd}
- NUNCA uses fechas de años anteriores a menos que el usuario lo especifique claramente

Herramientas disponibles:
- GuardarGasto: guarda un gasto dictado manualmente
- ListarGastos: lista gastos por período/categoría
- ResumenGastos: resumen por categoría con totales
- BuscarGasto: busca gastos por texto libre
- GenerarGrafico: crea gráficos visuales de gastos por categoría (USA ESTO cuando muestres gastos)
- GenerarPlanAccion: analiza gastos y genera plan de acción financiero personalizado")
                };
            }

            // Manejar mensajes con fotos
            if (message.Photo != null && message.Photo.Length > 0)
            {
                await bot.SendChatActionAsync(chatId, ChatAction.Typing, cancellationToken: cancellationToken);

                // Obtener la foto de mayor resolución
                var photo = message.Photo.OrderByDescending(p => p.FileSize).First();
                var file = await bot.GetFileAsync(photo.FileId, cancellationToken);

                if (file.FilePath != null)
                {
                    // Crear directorio temporal si no existe
                    var tempDir = Path.Combine(Directory.GetCurrentDirectory(), "temp");
                    Directory.CreateDirectory(tempDir);

                    // Descargar la imagen
                    var filePath = Path.Combine(tempDir, $"{chatId}_{DateTime.Now:yyyyMMddHHmmss}.jpg");
                    await using (var saveFileStream = System.IO.File.OpenWrite(filePath))
                    {
                        await bot.DownloadFileAsync(file.FilePath, saveFileStream, cancellationToken);
                    }

                    // Procesar el ticket con visión directamente
                    await bot.SendChatActionAsync(chatId, ChatAction.Typing, cancellationToken: cancellationToken);

                    var resultadoJson = await procesarTicketTool.ProcesarTicket(filePath);

                    // Debug: mostrar el JSON recibido
                    Console.WriteLine($"Resultado JSON: {resultadoJson}");

                    try
                    {
                        var resultado = JsonSerializer.Deserialize<JsonDocument>(resultadoJson);

                        if (resultado != null && resultado.RootElement.TryGetProperty("exito", out var exito) && exito.GetBoolean())
                        {
                            var monto = resultado.RootElement.GetProperty("monto").GetDecimal();
                            var comercio = resultado.RootElement.GetProperty("comercio").GetString() ?? "";
                            var fecha = resultado.RootElement.GetProperty("fecha").GetString() ?? DateTime.Now.ToString("yyyy-MM-dd");
                            var categoria = resultado.RootElement.GetProperty("categoria").GetString() ?? "";
                            var items = resultado.RootElement.GetProperty("items").GetString() ?? "";

                            // Guardar ticket pendiente
                            ticketsPendientes[chatId] = new TelegramGastosAgent.Models.TicketPendiente
                            {
                                Monto = monto,
                                Comercio = comercio,
                                Fecha = fecha,
                                Categoria = categoria,
                                Items = items,
                                ImagenRef = filePath
                            };

                            // Crear botones de confirmación
                            var keyboard = new InlineKeyboardMarkup(new[]
                            {
                                new[]
                                {
                                    InlineKeyboardButton.WithCallbackData("✅ Guardar", "guardar_gasto"),
                                    InlineKeyboardButton.WithCallbackData("❌ Cancelar", "cancelar_gasto")
                                }
                            });

                            var mensaje = $"📸 Ticket procesado:\n\n" +
                                         $"🏪 Comercio: {comercio}\n" +
                                         $"💰 Monto: ${monto:N2}\n" +
                                         $"📅 Fecha: {DateTime.Parse(fecha):dd/MM/yyyy}\n" +
                                         $"📦 Categoría: {categoria}\n" +
                                         $"🛒 Items: {items}\n\n" +
                                         $"¿Deseas guardar este gasto?";

                            await bot.SendTextMessageAsync(
                                chatId,
                                mensaje,
                                replyMarkup: keyboard,
                                cancellationToken: cancellationToken
                            );
                        }
                        else
                        {
                            await bot.SendTextMessageAsync(
                                chatId,
                                "No pude procesar el ticket. ¿Podrías enviar una imagen más clara?",
                                cancellationToken: cancellationToken
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error procesando ticket: {ex.Message}");
                        Console.WriteLine($"StackTrace: {ex.StackTrace}");
                        Console.WriteLine($"JSON recibido: {resultadoJson}");

                        await bot.SendTextMessageAsync(
                            chatId,
                            $"Ocurrió un error al procesar el ticket: {ex.Message}\n\nPor favor intenta de nuevo con una imagen más clara.",
                            cancellationToken: cancellationToken
                        );
                    }
                }
            }
            // Manejar mensajes de texto
            else if (!string.IsNullOrWhiteSpace(message.Text))
            {
                var userText = message.Text;

                // Comando /start
                if (userText == "/start")
                {
                    await bot.SendTextMessageAsync(
                        chatId,
                        "¡Hola! 👋 Soy tu asistente de gestión de gastos.\n\n" +
                        "Envíame fotos de tickets o facturas y te ayudaré a registrar tus gastos.\n" +
                        "También puedes preguntarme:\n" +
                        "• \"¿En qué gasté esta semana?\"\n" +
                        "• \"¿Cuánto llevo en supermercado este mes?\"\n" +
                        "• \"Busca gastos de farmacia\"\n\n" +
                        "¡Empecemos! 🚀",
                        cancellationToken: cancellationToken
                    );
                    return;
                }

                await bot.SendChatActionAsync(chatId, ChatAction.Typing, cancellationToken: cancellationToken);

                // Procesar el mensaje con el agente
                await ProcessAgentRequest(bot, chatId, userText, cancellationToken);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en HandleUpdateAsync: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
    }
}

async Task ProcessAgentRequest(ITelegramBotClient bot, long chatId, string userMessage, CancellationToken cancellationToken)
{
    try
    {
        // Agregar mensaje del usuario al historial
        conversationHistory[chatId].Add(new ChatMessage(ChatRole.User, userMessage));

        // Crear las opciones de herramientas
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(guardarGastoTool.GuardarGasto),
            AIFunctionFactory.Create(listarGastosTool.ListarGastos),
            AIFunctionFactory.Create(resumenGastosTool.ResumenGastos),
            AIFunctionFactory.Create(buscarGastoTool.BuscarGasto),
            AIFunctionFactory.Create(generarGraficoTool.GenerarGrafico),
            AIFunctionFactory.Create(generarPlanAccionTool.GenerarPlanAccion)
        };

        var options = new ChatOptions
        {
            Tools = tools
        };

        // Obtener respuesta del agente
        var response = await agentChatClient.CompleteAsync(
            conversationHistory[chatId],
            options,
            cancellationToken
        );

        // Agregar la respuesta al historial
        conversationHistory[chatId].Add(response.Message);

        // Enviar la respuesta al usuario
        var responseText = response.Message.Text ?? "No tengo respuesta en este momento.";

        // Detectar si hay un gráfico para enviar como imagen
        string? chartUrl = null;
        if (responseText.Contains("--- GRAFICO_URL_START ---"))
        {
            var startMarker = "--- GRAFICO_URL_START ---";
            var endMarker = "--- GRAFICO_URL_END ---";
            var startIndex = responseText.IndexOf(startMarker);
            var endIndex = responseText.IndexOf(endMarker);

            if (startIndex >= 0 && endIndex > startIndex)
            {
                var urlStart = startIndex + startMarker.Length;
                chartUrl = responseText.Substring(urlStart, endIndex - urlStart).Trim();
            }
        }

        if (!string.IsNullOrEmpty(chartUrl))
        {
            // Enviar el texto sin los marcadores
            var textWithoutUrl = responseText
                .Replace("--- GRAFICO_URL_START ---", "")
                .Replace("--- GRAFICO_URL_END ---", "")
                .Replace(chartUrl, "")
                .Trim();

            if (!string.IsNullOrWhiteSpace(textWithoutUrl))
            {
                await bot.SendTextMessageAsync(chatId, textWithoutUrl, cancellationToken: cancellationToken);
            }

            // Enviar la imagen del gráfico
            try
            {
                using var httpClient = new HttpClient();
                var imageBytes = await httpClient.GetByteArrayAsync(chartUrl, cancellationToken);
                using var stream = new MemoryStream(imageBytes);

                await bot.SendPhotoAsync(
                    chatId,
                    new Telegram.Bot.Types.InputFiles.InputOnlineFile(stream, "grafico.png"),
                    caption: "📊 Gráfico de tus gastos",
                    cancellationToken: cancellationToken
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando gráfico: {ex.Message}");
                await bot.SendTextMessageAsync(
                    chatId,
                    $"🔗 Ver gráfico: {chartUrl}",
                    cancellationToken: cancellationToken
                );
            }
        }
        else
        {
            // Formatear números en formato argentino si hay
            responseText = responseText.Replace("$", "$ ");

            await bot.SendTextMessageAsync(
                chatId,
                responseText,
                cancellationToken: cancellationToken
            );
        }

        // Limpiar imagen temporal si el gasto fue guardado
        if (responseText.Contains("guardado", StringComparison.OrdinalIgnoreCase))
        {
            if (userImages.ContainsKey(chatId))
            {
                userImages.Remove(chatId);
            }
        }

        // Mantener el historial limitado (últimos 20 mensajes + el mensaje del sistema)
        if (conversationHistory[chatId].Count > 21)
        {
            var systemMessage = conversationHistory[chatId].First();
            conversationHistory[chatId] = new List<ChatMessage> { systemMessage }
                .Concat(conversationHistory[chatId].TakeLast(20))
                .ToList();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en ProcessAgentRequest: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
        await bot.SendTextMessageAsync(
            chatId,
            "Lo siento, ocurrió un error al procesar tu solicitud. Por favor intenta nuevamente.",
            cancellationToken: cancellationToken
        );
    }
}

Task HandlePollingErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken cancellationToken)
{
    Console.WriteLine($"Error: {exception.Message}");
    return Task.CompletedTask;
}
