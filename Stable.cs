using System.IO;
using System.Net;
using System.Net.Http;

namespace AsistentePC;

public partial class MainWindow
{
    // Si algo falla, lo avisa y sigue abierto
    void Protect() => System.Windows.Application.Current.DispatcherUnhandledException += (_, e) =>
    {
        e.Handled = true;
        busy = false;
        bubble.Thinking(false);
        ShowPanel();
        Print(Friendly(e.Exception));
        bubble.Face("triste");
    };

    static string Friendly(Exception ex) => ex switch
    {
        HttpRequestException { StatusCode: HttpStatusCode.Unauthorized } => "La clave de la IA no sirve. Crea otra en Groq y usa setx AI_KEY.",
        HttpRequestException { StatusCode: HttpStatusCode.TooManyRequests } => "Llegaste al límite gratis de la IA. Espera un rato.",
        HttpRequestException { StatusCode: null } => "No hay conexión a internet o la red lo está bloqueando.",
        TaskCanceledException => "Tardó demasiado en responder. Intenta otra vez.",
        UnauthorizedAccessException => "Windows no permite hacer eso sin permisos.",
        IOException => "No pude usar un archivo. Puede que esté abierto en otra app.",
        _ => "Error: " + ex.Message
    };

    const string UserHelp = """
        APPS Y PESTAÑAS
          abre spotify · cierra la pestaña de youtube · cierra esto
        TEXTO
          copia esto y pégalo en word · léeme esto · responde
        MENSAJES
          léeme mis correos · qué hay en whatsapp
        ESTUDIO
          modo estudio · examen · resume esto · avísame en 10 minutos
        PANTALLA
          mira eso, ¿cómo se resuelve? · captura
        OTROS
          buenos días · dime mis archivos · ponte morado · actualízate · salir
        CHARLA Y DIVERSIÓN (sin internet)
          hola · quién eres · chiste · adivinanza · dato curioso · motívame · juguemos · cara o cruz
        UTILIDADES (sin internet)
          agrega tarea ... · mis tareas · borra tarea 1 · batería · cuánto espacio tengo
          crea una contraseña · inicia cronómetro · Ctrl+Alt+L esconde la mascota
        COMUNIDAD
          compartir lumi · sugerencia
        CONFIGURACIÓN
          conectar ia · privacidad · borrar permisos · no actualizar solo
        """;
}
