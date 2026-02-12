# Gemini Agentic Translator

 [![en](https://img.shields.io/badge/lang-en-blue.svg)](https://github.com/MarcosFHdev/Gemini-Agentic-Workflow/blob/master/README.md)

![.NET](https://img.shields.io/badge/.NET-10.0-blue) ![C#](https://img.shields.io/badge/C%23-14.0-blue) ![Status](https://img.shields.io/badge/status-experimental-yellow)

Aplicación de consola mínima e interactiva que demuestra un flujo de trabajo agentic para traducción usando Google Gemini (Gemini 2.5 Flash). Múltiples agentes de IA colaboran en secuencia: un `TranslatorAgent` traduce del español al idioma seleccionado por el usuario, y un `QualityAgent` revisa la traducción y sólo sugiere mejoras si detecta errores.

Características principales:
- Flujo de trabajo agentic secuencial usando `AgentWorkflowBuilder.BuildSequential`.
- Usa Gemini 2.5 Flash a través de `GeminiDotnet` y `Microsoft.Agents.AI`.
- Flujo interactivo que pide el idioma objetivo y tu API key de Gemini.
- Soporte completo para UTF-8 y texto multilingüe incluyendo japonés, emojis y otros caracteres Unicode.

## Requisitos
- Tener instalado el SDK de .NET 10 o superior.
- Contar con una API key de Google Gemini (Gemini). La aplicación solicitará la API key en tiempo de ejecución.

## Instalación y ejecución
1. Clona o copia el repositorio en tu equipo.
2. Abre una terminal y navega al directorio del proyecto que contiene `Program.cs`.
3. Compila el proyecto:

```
dotnet build
```

4. Ejecuta la aplicación:

```
dotnet run
```

Al ejecutar, el programa:
- Pedirá el idioma objetivo (por ejemplo: japonés, francés, alemán, etc.).
- Te pedirá confirmar el idioma.
- Solicitara tu API key de Gemini.
- Aceptará el texto a traducir y mostrará la traducción seguida (si es necesario) por sugerencias de calidad del agente revisor.

## Nota sobre caracteres y fuentes
La aplicación utiliza codificación UTF-8 y soporta una amplia gama de caracteres Unicode. Para asegurar la correcta visualización de caracteres como japonés, chino o emojis en la consola, utiliza una fuente que incluya esos glifos (por ejemplo: `MS Gothic`, `Cascadia Code` u otra fuente compatible con Unicode) y asegúrate de que tu terminal esté configurado en codificación UTF-8.

En Windows, puede que necesites seleccionar una fuente adecuada en las propiedades de la consola o usar Windows Terminal con un perfil que use una fuente compatible con Unicode.

## Detalles de implementación (breve)
- Modelo: Gemini 2.5 Flash.
- Flujo: Secuencial; primero traducción y luego revisión de calidad.
- Agentes utilizados: `TranslatorAgent` (realiza la traducción) y `QualityAgent` (revisa la traducción resultante).
- Librerías: `GeminiDotnet`, `Microsoft.Agents.AI`, `Microsoft.Extensions.AI`.

---
> "Este readme esta hecho con un agente el resto del codigo no"
