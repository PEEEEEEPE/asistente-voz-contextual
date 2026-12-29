using System.Text.RegularExpressions;

namespace AsistentePC;

// Traduce la forma de hablar a los comandos de la app. Para enseñarle más, agrega palabras aquí.
static class Words
{
    // Relleno que se ignora al principio
    const string Filler = "porfa|porfis|por favor|oye|hey|ey|ahora|luego|despues|quiero que|quiero|necesito|puedes|podes|me|que";

    // El orden importa: las frases largas van antes que las cortas
    static readonly (string Command, string Ways)[] Verbs =
    {
        ("seleccionar todo", "seleccionar todo|selecciona todo|seleccioname todo|marca todo|marcar todo|sombrea todo"),
        ("pegar en ", "pegar en|pega en|pegame en|pegalo en|pegar dentro de"),
        ("pegar", "pegar|pega|pegame|pegalo"),
        ("copiar", "copiar|copia|copiame|copialo"),
        ("abrir ", "abrir|abre|abreme|abri|abrime|abras|inicia|iniciar|iniciame|lanza|lanzar|ejecuta|ejecutar|arranca|metete a|entra a|entra en"),
        ("escribir ", "escribir|escribe|escribeme|escribi|escribime|pon|poner|ponme|anota|anotar|apunta|redacta|teclea"),
        ("ir a ", "ir a|ve a|anda a|cambia a|cambiate a|pasate a|muestrame|enfoca"),
        ("clic ", "clic en|click en|dale clic en|dale click en|clic|click|presiona en|pulsa en"),
        ("esperar ", "esperar|espera|esperate|aguarda|pausa"),
        ("leer", "leer|lee|leeme|leelo|leemelo"),
        ("callar", "callar|callate|deja de leer|para de leer|ya no leas"),
        ("revisar ", "revisar|revisa|revisame|checa|chequea"),
        ("buscar ", "buscar|busca|buscame|googlea"),
        ("subir volumen", "subir volumen|subir el volumen|sube el volumen|sube volumen|subele|mas volumen"),
        ("bajar volumen", "bajar volumen|bajar el volumen|baja el volumen|baja volumen|bajale|menos volumen"),
        ("silenciar", "silenciar|silencia|mute|quita el sonido"),
        ("captura", "captura de pantalla|toma una captura|haz una captura|captura|screenshot"),
        ("minimizar", "minimizar|minimiza|minimizame"),
        ("cerrar ", "cerrar|cierra|cierrame|cerrame")
    };

    static readonly Dictionary<string, string> Programs = new()
    {
        ["bloc de notas"] = "bloc de notas|block de notas|blok de notas|blog de notas|bloc|notas|notepad",
        ["calculadora"] = "calculadora|calcu|calculador",
        ["explorador"] = "explorador|explorador de archivos|mis archivos|archivos|carpetas",
        ["chrome"] = "chrome|google chrome|google|crome",
        ["msedge"] = "edge|navegador|internet",
        ["paint"] = "paint|pain|dibujo",
        ["word"] = "word|wor|guord",
        ["excel"] = "excel|exel",
        ["configuracion"] = "configuracion|ajustes",
        ["opera"] = "opera|opera gx|opera ge equis|opera gx browser|navegador opera",
        ["spotify"] = "spotify|espotify|spotifai|espotifai",
        ["steam"] = "steam|estim|stim|esteam",
        ["discord"] = "discord|discor|discordia",
        ["bloodstrike"] = "bloodstrike|blood strike|blod strike|blad strike",
        ["roblox"] = "roblox|roblos|robloc",
        ["minecraft"] = "minecraft|maincra|mincraft|maincraft",
        ["powerpoint"] = "powerpoint|power point|pauer point|diapositivas",
        ["visual studio code"] = "visual studio code|vs code|visual code",
        ["telegram"] = "telegram|telegran",
        ["zoom"] = "zoom|sum"
    };

    // Formas de pedir "lleva lo seleccionado a tal lugar"
    const string SendPattern = @"^(?:(?:porfa|porfis|por favor|oye|puedes|podes|quiero que|necesito que)[\s,]+)*(?:(?:copia|copiar|copiame|pasa|pasar|pasame|manda|mandar|mandame|envia|enviar|enviame|mueve|mover|lleva|llevar|pon|poner|ponme|pega|pegar|pegame|mete|meter|agrega|coloca|traslada|guarda|tira)\s+(?:esto|eso|todo esto|(?:este|ese|el|esta|esa|la) (?:texto|parrafo|enlace|link|url|imagen|foto|informacion|info|contenido|codigo|direccion|seleccion)(?: seleccionad[oa])?|lo seleccionado|lo marcado|lo que (?:seleccione|marque|sombree))(?:\s+y\s+(?:(?:copialo|copiala|pasalo|pasala|mandalo|mandala|envialo|enviala|muevelo|llevalo|ponlo|ponla|pegalo|pegala|metelo|agregalo|colocalo|guardalo)|pega|(?:copia|copiar|copiame|pasa|pasar|pasame|manda|mandar|mandame|envia|enviar|enviame|mueve|mover|lleva|llevar|pon|poner|ponme|pega|pegar|pegame|mete|meter|agrega|coloca|traslada|guarda|tira)))?|(?:copialo|copiala|pasalo|pasala|mandalo|mandala|envialo|enviala|muevelo|llevalo|ponlo|ponla|pegalo|pegala|metelo|agregalo|colocalo|guardalo)|(?:copia|copiar|copiame) y (?:pega|pegar|pegalo)|copia|copiar|copiame)\s+(?:a|al|en|para|hacia|dentro de)\s+(?:(?:el|la|un|una|mi)\s+)?(?:(?:app|aplicacion|programa|ventana) (?:de )?)?(.+?)(?:[\s,]+(?:porfa|porfis|por favor))?(?:\s+y\s+(.+?))?[\s.!]*$";

    const string MessagePattern = @"^[\s¿]*(?:(?:oye|porfa)[\s,]+)?(?:dime si |revisa si |mira si )?(?:me (?:escribio|mando(?: un)?(?: mensaje| correo)?|envio(?: un)?(?: mensaje| correo)?|hablo) |(?:tengo|hay) (?:un )?(?:mensajes?|correos?|algo) de |(?=.+ me (?:escribio|mando(?: un)?(?: mensaje| correo)?|envio(?: un)?(?: mensaje| correo)?|hablo)[\s?.!]*$))(.+?)(?: me (?:escribio|mando(?: un)?(?: mensaje| correo)?|envio(?: un)?(?: mensaje| correo)?|hablo))?[\s?.!]*$";

    // Para que entienda más sin gastar, agrega frases aquí
    static readonly (string Says, string Command)[] Simple =
    {
        ("quiero (?:oir|escuchar) musica|pon(?:me)? musica", "abrir spotify"),
        ("(?:esta )?muy (?:fuerte|alto)|bajale un poco", "bajar volumen"),
        ("no (?:se )?(?:oye|escucha)(?: nada)?|esta muy bajo", "subir volumen"),
        ("(?:quiero |voy a )?(?:hacer|escribir) una carta", "abrir word"),
        ("(?:quiero |voy a )?(?:ver|mirar) videos?", "abrir youtube"),
        ("(?:quiero )?jugar", "abrir steam"),
        ("(?:necesito |quiero )?(?:hacer )?(?:una )?(?:cuenta|calcular)", "abrir calculadora"),
        (@"(?:cierra|cerrar|quita) (?:esta|esa|la) pesta\w*", "cerrar pestaña"),
        ("(?:cierra|quita) (?:esto|eso)", "cerrar"),
        ("(?:esconde|quita) (?:esto|eso) de en medio", "minimizar")
    };

    static string Plain(string s) => new(s.ToLowerInvariant().Select(c => c switch
    {
        'á' => 'a', 'é' => 'e', 'í' => 'i', 'ó' => 'o', 'ú' => 'u', _ => c
    }).ToArray());

    public static List<string> Understand(string text)
    {
        var verbs = string.Join("|", Verbs.Select(v => v.Ways));
        var result = new List<string>();
        foreach (var part in Regex.Split(text, @"\s*(?:;| y luego | y despu[eé]s )\s*", RegexOptions.IgnoreCase))
        {
            var rest = part.Trim();
            // "copia esto a bloc de notas": copiar lo seleccionado y pegarlo en ese lugar
            var send = Regex.Match(Plain(rest), SendPattern);
            if (send.Success)
            {
                var place = Program(rest.Substring(send.Groups[1].Index, send.Groups[1].Length));
                result.Add("copiar");
                result.Add("pegar en " + (place == "msedge" ? "edge" : place));
                // Si después pides otra cosa ("... y minimiza"), sigue con ella
                rest = send.Groups[2].Success ? rest.Substring(send.Groups[2].Index, send.Groups[2].Length) : "";
            }
            // Frases comunes que no necesitan IA
            var simple = Simple.FirstOrDefault(p => Regex.IsMatch(Plain(rest), "^(?:" + p.Says + @")[\s.!]*$"));
            if (simple.Command != null) { result.Add(simple.Command); continue; }
            var ask = Regex.Match(Plain(rest), MessagePattern);
            if (ask.Success && !Regex.IsMatch(Plain(rest), "^(escrib|pon|copia|busca|anota)"))
            {
                var who = rest.Substring(ask.Groups[1].Index, ask.Groups[1].Length);
                result.Add("mensajes de " + Regex.Replace(who, "^(el|la|mi) ", "", RegexOptions.IgnoreCase));
                continue;
            }
            while (rest.Length > 0)
            {
                // Separa en " y " solo si sigue otra orden y no es texto a escribir
                var command = Translate(rest);
                var and = Regex.Match(Plain(rest), $@" y (?=(?:{verbs})\b)");
                if (and.Success && !command.StartsWith("escribir ") && (!command.StartsWith("copiar ") || command.StartsWith("copiar y ")))
                {
                    result.Add(Translate(rest[..and.Index]));
                    rest = rest[(and.Index + and.Length)..];
                }
                else { result.Add(command); break; }
            }
        }
        // Copiar antes de abrir otra app, o se pierde lo seleccionado
        if (result.Any(c => c.StartsWith("buscar seleccion")) && !result.Contains("copiar"))
            result.Insert(0, "copiar");
        return result;
    }

    static string Translate(string text)
    {
        var skip = Regex.Match(Plain(text), $@"^(?:(?:{Filler})\b[\s,]*)*").Length;
        text = text[skip..].Trim();
        // El dictado suele poner un punto al final
        if (!Regex.IsMatch(Plain(text), @"^(escrib|pon|anota|apunta|redacta|teclea)")) text = text.TrimEnd('.', '!', '?', ' ');
        text = FixVerb(text);
        var plain = Plain(text);
        foreach (var (command, ways) in Verbs)
        {
            var match = Regex.Match(plain, $@"^(?:{ways})\b");
            if (!match.Success) continue;
            var arg = text[match.Length..].Trim();
            // "copia este texto" se refiere a lo seleccionado, no a esas palabras
            if (command == "copiar")
                arg = Regex.Replace(arg, @"^(esto|eso|este texto|ese texto|el texto( seleccionado)?|lo seleccionado|lo marcado)(?=\s+y\s|[\s.!]*$)[\s.!]*", "", RegexOptions.IgnoreCase);
            if (command is "subir volumen" or "bajar volumen" or "silenciar" or "captura" or "minimizar" or "leer" or "callar") return command;
            if (command == "cerrar ")
                arg = Regex.Replace(arg, @"^(?:(?:esto|esta|la|el)\s+)*(?:(?:ventana|pesta[ñn]a)\b\s*)?(?:(?:de|del)\s+)?", "", RegexOptions.IgnoreCase);
            // "busca esto" se refiere a lo seleccionado
            if (command == "buscar ")
                arg = Regex.Replace(arg, @"^(esto|eso|este texto|ese texto|lo seleccionado)(?=\s+en youtube|[\s.!?]*$)", "seleccion", RegexOptions.IgnoreCase);
            if (command is "escribir " or "copiar")
                return arg.Length == 0 ? command.Trim() : command.Trim() + " " + arg;

            arg = Regex.Replace(arg, @"[\s,]*\b(porfa|porfis|por favor)\b[\s.!]*$", "", RegexOptions.IgnoreCase);
            if (command == "clic " && !arg.Any(char.IsDigit)) return "pulsar " + arg;
            if (command is "clic " or "esperar ")
                return command + string.Join(" ", Regex.Matches(arg, @"\d+").Select(m => m.Value));
            if (command is "pegar en " or "ir a ")
                arg = Regex.Replace(arg, @"^(?:(?:el|la|los|las|un|una)\s+)+", "", RegexOptions.IgnoreCase);
            if (command is "abrir ")
            {
                arg = Regex.Replace(arg, @"^(?:(?:el|la|los|las|un|una|programa|aplicacion|app)\s+)+", "", RegexOptions.IgnoreCase);
                arg = Regex.Replace(arg, @"^(?:pesta[ñn]a|ventana)\s+(?:(?:de|del)\s+)?|\s+en (?:opera|el navegador)$", "", RegexOptions.IgnoreCase);
                arg = Program(arg);
            }
            return (command + arg).Trim();
        }
        return text;
    }

    // Corrige una letra mal en la primera palabra: "abrre" -> "abre"
    static string FixVerb(string text)
    {
        var first = Plain(text).Split(' ')[0];
        var words = Verbs.SelectMany(v => v.Ways.Split('|')).Where(w => !w.Contains(' ')).ToList();
        if (first.Length < 3 || words.Contains(first) || Verbs.Any(v => Regex.IsMatch(Plain(text), $@"^(?:{v.Ways})\b"))) return text;
        var close = words.FirstOrDefault(w => w.Length >= 4 && Distance(first, w) == 1);
        return close == null ? text : close + text[first.Length..];
    }

    // Reconoce el programa aunque tenga una o dos letras mal
    static string Program(string name)
    {
        var plain = Plain(name);
        var best = Programs
            .SelectMany(p => p.Value.Split('|').Select(way => (p.Key, Distance: Distance(plain, way), way.Length)))
            .OrderBy(x => x.Distance).First();
        int allowed = best.Length >= 8 ? 2 : best.Length >= 5 ? 1 : 0;
        return best.Distance <= allowed ? best.Key : name;
    }

    static int Distance(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++)
        {
            int diagonal = row[0];
            row[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }
        return row[b.Length];
    }
}
