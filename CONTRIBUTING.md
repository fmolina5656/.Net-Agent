# 🤝 Guía de Contribución

¡Gracias por tu interés en contribuir a Telegram Gastos Agent! Este documento te guiará en el proceso.

---

## 🌟 Formas de Contribuir

- 🐛 **Reportar bugs**: Abre un issue describiendo el problema
- 💡 **Sugerir features**: Comparte tus ideas en issues
- 📝 **Mejorar documentación**: Corrige typos, agrega ejemplos
- 🔧 **Agregar funcionalidades**: Envía pull requests
- 🌍 **Traducciones**: Ayuda a soportar más idiomas

---

## 🚀 Getting Started

### 1. Fork y Clone

```bash
# Fork el repo en GitHub, luego:
git clone https://github.com/TU-USUARIO/telegram-gastos-agent.git
cd telegram-gastos-agent
```

### 2. Configura el Entorno

```bash
cd TelegramGastosAgent
dotnet restore
dotnet build
```

Configura tus variables de entorno:
```bash
export TELEGRAM_BOT_TOKEN="tu_token"
export OPENAI_API_KEY="tu_api_key"
```

### 3. Crea una Rama

```bash
git checkout -b feature/mi-nueva-funcionalidad
# o
git checkout -b fix/descripcion-del-bug
```

---

## 📋 Convenciones de Código

### Estilo C#
- Usa **PascalCase** para clases y métodos públicos
- Usa **camelCase** para variables locales
- Usa **_camelCase** para campos privados
- Indentación: 4 espacios

### Ejemplo
```csharp
public class MiNuevaTool
{
    private readonly GastosRepository _repository;

    public MiNuevaTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Descripción clara de qué hace")]
    public async Task<string> MiMetodo(
        [Description("Descripción del parámetro")] string parametro)
    {
        var resultado = await _repository.GetAllAsync();
        return resultado.ToString();
    }
}
```

---

## 🛠️ Agregar una Nueva Tool

### Paso 1: Crea el archivo
`Tools/MiNuevaTool.cs`

```csharp
using System.ComponentModel;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class MiNuevaTool
{
    private readonly GastosRepository _repository;

    public MiNuevaTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Descripción que el LLM usará para decidir cuándo usar esta tool")]
    public async Task<string> MiMetodo(
        [Description("Descripción del parámetro para el LLM")]
        string parametro)
    {
        // Tu lógica aquí
        var datos = await _repository.GetAllAsync();

        // Procesa los datos

        // Retorna string que el LLM recibirá
        return "Resultado en texto";
    }
}
```

### Paso 2: Registra en Program.cs

```csharp
// Crear instancia
var miNuevaTool = new MiNuevaTool(repository);

// Agregar a tools
var tools = AIFunctionFactory.Create(new[]
{
    // ... tools existentes
    AIFunctionFactory.Create(miNuevaTool.MiMetodo)
});
```

### Paso 3: Actualiza el System Prompt

En `Program.cs`, agrega documentación en el system prompt:
```csharp
new ChatMessage(ChatRole.System, $@"
...
Herramientas disponibles:
- ...
- MiMetodo: [cuándo usarla]
")
```

---

## ✅ Checklist para Pull Request

Antes de enviar tu PR, verifica:

- [ ] El código compila sin errores (`dotnet build`)
- [ ] Sigue las convenciones de código del proyecto
- [ ] Has probado la funcionalidad manualmente
- [ ] Agregaste `[Description]` attributes apropiados
- [ ] Actualizaste el README si es necesario
- [ ] Tu commit message es descriptivo

---

## 📝 Commits

### Formato
```
tipo: descripción breve

Descripción más detallada si es necesario
```

### Tipos
- `feat`: Nueva funcionalidad
- `fix`: Corrección de bug
- `docs`: Cambios en documentación
- `refactor`: Refactorización sin cambiar funcionalidad
- `test`: Agregar o modificar tests
- `chore`: Cambios menores (dependencias, config, etc.)

### Ejemplos
```bash
git commit -m "feat: agregar exportación a Excel"
git commit -m "fix: corregir formato de fecha en ResumenGastos"
git commit -m "docs: actualizar ejemplos en README"
```

---

## 🐛 Reportar Bugs

Usa el template de issue e incluye:

1. **Descripción**: ¿Qué pasó?
2. **Pasos para reproducir**:
   ```
   1. Envía mensaje "X"
   2. El bot responde "Y"
   3. Error: "Z"
   ```
3. **Comportamiento esperado**: ¿Qué debería pasar?
4. **Screenshots**: Si aplica
5. **Entorno**:
   - OS: Windows/Linux/macOS
   - .NET version: `dotnet --version`
   - Versión del proyecto: commit hash o tag

---

## 💡 Sugerir Features

Antes de sugerir un feature:
1. Busca si ya existe un issue similar
2. Piensa si encaja con el propósito del proyecto
3. Considera la complejidad vs beneficio

En el issue, incluye:
- **Descripción**: ¿Qué quieres agregar?
- **Motivación**: ¿Por qué es útil?
- **Ejemplo de uso**: Cómo se usaría
- **Implementación sugerida**: Si tienes ideas técnicas

---

## 🔍 Review Process

1. Tu PR será revisado por mantenedores
2. Pueden pedir cambios o aclaraciones
3. Una vez aprobado, será mergeado
4. Tu contribución aparecerá en el README

---

## 🎯 Áreas que Necesitan Ayuda

Contribuciones especialmente bienvenidas en:

- [ ] **Tests**: El proyecto no tiene tests aún
- [ ] **Exportar datos**: Excel, CSV, PDF
- [ ] **Múltiples monedas**: Soporte para USD, EUR, etc.
- [ ] **Notificaciones**: Recordatorios de presupuesto
- [ ] **Dashboard web**: Visualización en navegador
- [ ] **Documentación**: Más ejemplos y tutoriales
- [ ] **Traducciones**: Inglés, Portugués, etc.

---

## ❓ Preguntas

Si tienes dudas sobre cómo contribuir:
1. Revisa issues existentes
2. Lee la [documentación técnica](./EXPLICACION_TECNICA.md)
3. Abre un issue con tu pregunta
4. Contacta a los mantenedores

---

## 📜 Código de Conducta

- Sé respetuoso con otros contribuyentes
- Acepta feedback constructivo
- Enfócate en lo mejor para el proyecto
- Ayuda a crear un ambiente inclusivo

---

## 🙏 Agradecimientos

Todos los contribuyentes serán reconocidos en el README.

¡Gracias por hacer este proyecto mejor! 🎉
