# Asistente PC

Asistente ligero para Windows con estilo gamer. Abre programas, escribe, copia, pega y hace clic con comandos en español.

## Sin permisos de administrador
Sube el proyecto a GitHub, abre **Actions**, entra en la última ejecución correcta y descarga **AsistentePC**. Descomprime y abre el .exe; no hay que instalar .NET.

## Compilar
Necesitas el [SDK de .NET 8](https://dotnet.microsoft.com/download).

    dotnet run
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publicar

## Uso
Ponte en la ventana donde quieres actuar, pulsa **Ctrl+Alt+Espacio**, escribe y pulsa Enter.

    abrir bloc de notas; escribir Hola mundo
    seleccionar todo; copiar; abrir bloc de notas; pegar

Escribe `ayuda` para ver todos los comandos.

## IA (opcional)
Con [Ollama](https://ollama.com) instalado y un modelo descargado:

    setx AI_MODEL nombre-del-modelo

Reinicia la terminal y la app, y escribe `ia abre la calculadora`. La app muestra el plan y pide confirmación.
Para usar otra API compatible con OpenAI, define también `AI_URL` y `AI_KEY`. Nunca subas tu clave a GitHub.
Un modelo local consume bastante RAM mientras está cargado.
