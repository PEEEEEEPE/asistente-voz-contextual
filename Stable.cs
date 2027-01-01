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
        HttpRequestException { StatusCode: HttpStatusCode.Unauthorized } => "La clave de la IA no sirve. Di \"desconectar ia\" y luego \"conectar ia\".",
        HttpRequestException { StatusCode: HttpStatusCode.TooManyRequests } => "Llegaste al límite gratis de la IA. Espera un rato.",
        HttpRequestException { StatusCode: null } => "No hay conexión a internet o la red lo está bloqueando.",
        TaskCanceledException => "Tardó demasiado en responder. Intenta otra vez.",
        UnauthorizedAccessException => "Windows no permite hacer eso sin permisos.",
        IOException => "No pude usar un archivo. Puede que esté abierto en otra app.",
        _ => "Error: " + ex.Message
    };

    const string UserHelp = """
        ESTUDIO (selecciona un texto y di)
          •  resume esto
          •  explica esto
          •  léeme esto
          •  examen
          •  anota esto
          •  mis apuntes

        ESCRITURA
          •  corrige esto
          •  mejora esto
          •  traduce esto al inglés
          •  cuenta las palabras

        NOTAS (sin internet)
          •  promedio de 8 9 7.5
          •  llevo 6.5 en el 60% y quiero 7

        ORGANIZACIÓN
          •  agrega tarea ...
          •  mis tareas
          •  borra tarea 1
          •  avísame en 10 minutos
          •  qué me toca hoy
          •  modo estudio

        CORREO Y APPS
          •  léeme mis correos
          •  qué hay en whatsapp
          •  abre word
          •  mira eso, ¿cómo se resuelve?

        PANEL COMPLETO
          •  panel
          •  deshacer

        CONFIGURACIÓN
          •  conectar ia
          •  privacidad
          •  borrar permisos
          •  actualízate
          •  salir
          •  Ctrl+Alt+L esconde la mascota
          •  compartir lumi
          •  sugerencia
        """;
}
