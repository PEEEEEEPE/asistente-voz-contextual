// El cerebro sin conexión de Lumi
const last = {};
function pick(kind, options) {
  let i = Math.floor(Math.random() * options.length);
  if (i === last[kind]) i = (i + 1) % options.length;
  return options[last[kind] = i];
}
const plain = t => t.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/[¿?¡!,]/g, " ").replace(/\s+/g, " ").trim().replace(/\.$/, "");
// Calculadora sin ejecutar código: sumas, restas, productos, divisiones y paréntesis
function calc(expression) {
  const t = expression.replace(/x/g, "*").match(/\d+(?:\.\d+)?|[-+*\/()]/g) || [];
  let i = 0;
  const factor = () => {
    if (t[i] === "-") { i++; return -factor(); }
    if (t[i] === "(") { i++; const v = sum(); return t[i++] === ")" ? v : NaN; }
    return /^\d/.test(t[i] || "") ? Number(t[i++]) : NaN;
  };
  const product = () => { let v = factor(); while (t[i] === "*" || t[i] === "/") v = t[i++] === "*" ? v * factor() : v / factor(); return v; };
  const sum = () => { let v = product(); while (t[i] === "+" || t[i] === "-") v = t[i++] === "+" ? v + product() : v - product(); return v; };
  const result = sum();
  return i === t.length ? result : NaN;
}
function offline(text, store) {
  const said = plain(text).replace(/^lumi /, "").replace(/ lumi$/, "");
  if (/^(hola|holi|ola|hey|buenas|que onda|que tal|saludos|hola que tal|lumi)$/.test(said))
    return pick("hola", ["¡Hola! ¿Qué tal?", "¡Hey! ¿Cómo va todo?", "¡Buenas! ¿Qué hacemos hoy?", "¡Hola, hola! Aquí estoy."]);
  if (/^(hola )?como (estas|te va)$/.test(said)) return pick("estas", ["Muy bien, ¿y tú?", "¡Con mucha energía! ¿Qué tal tu día?"]);
  if (/^(quien eres|como te llamas|cual es tu nombre|que eres|presentate)$/.test(said))
    return pick("quien", ["Soy Lumi, tu asistente.", "Me llamo Lumi.", "¡Lumi, a tus órdenes!", "Soy Lumi, aquí para ayudarte."]);
  if (/^(muchas )?gracias$/.test(said)) return pick("gracias", ["¡Con gusto!", "Para eso estoy.", "¡De nada!"]);
  let g = said.match(/^(?:saca(?:me)? )?(?:el )?promedio(?: de)? ((?:\d+(?:\.\d+)?(?: y)? ?)+)$/);
  if (g) { const n = g[1].split(" ").filter(x => x && x !== "y").map(Number); return "Tu promedio es " + Math.round(n.reduce((a, b) => a + b) / n.length * 100) / 100 + "."; }
  g = said.match(/^llevo (\d+(?:\.\d+)?) (?:en|de)(?: el| un)? (\d+) ?(?:%|por ciento)? y (?:quiero|necesito)(?: sacar)? (\d+(?:\.\d+)?)$/);
  if (g) {
    const [now, done, goal] = g.slice(1).map(Number);
    if (done <= 0 || done >= 100) return "El porcentaje que llevas debe estar entre 1 y 99.";
    const need = Math.round((goal * 100 - now * done) / (100 - done) * 100) / 100;
    if (need <= 0) return "Ya alcanzaste esa nota.";
    return "Necesitas " + need + " en el " + (100 - done) + " % que falta." + (goal <= 10 && need > 10 ? " En escala de 10 ya no alcanza." : "");
  }
  g = text.trim().match(/^(?:cuenta (?:las )?palabras)\s*:\s*([\s\S]+)$/i);
  if (g) return "Son " + g[1].trim().split(/\s+/).length + " palabras.";
  if (/que hora es/.test(said)) return "Son las " + new Date().toLocaleTimeString("es", { hour: "numeric", minute: "2-digit" }) + ".";
  if (/que (dia|fecha) es/.test(said)) return "Hoy es " + new Date().toLocaleDateString("es", { weekday: "long", day: "numeric", month: "long" }) + ".";
  const sum = said.match(/^cuanto es ([\d\s.+\-*\/()x]+)$/);
  if (sum) { const r = calc(sum[1]); if (Number.isFinite(r)) return "Es " + Math.round(r * 100) / 100 + "."; }
  let tasks = []; try { tasks = JSON.parse(store.getItem("tareas")) || []; } catch (e) {}
  const save = () => store.setItem("tareas", JSON.stringify(tasks));
  let m;
  if ((m = text.trim().match(/^(agrega|añade|nueva) tarea (.+)$/i))) { tasks.push(m[2]); save(); return "Anotada. Tienes " + tasks.length + "."; }
  if ((m = said.match(/^(borra|quita) tarea (\d+)$/)) && tasks[m[2] - 1]) { tasks.splice(m[2] - 1, 1); save(); return "Borrada."; }
  if (said === "mis tareas") return tasks.length ? tasks.map((t, i) => i + 1 + ". " + t).join("\n") : "No tienes tareas.";
  if (said === "ayuda") return "Sin internet:\n• promedio de 8 9 7.5\n• llevo 6.5 en el 60% y quiero 7\n• agrega tarea ... / mis tareas\n• avísame en 5 minutos\n• cuenta palabras: tu texto\n• cuánto es 5 x 8\nCon internet: resume, explica, corrige o hazme preguntas (toca 🔑 para poner tu clave de Groq).";
  return null;
}
if (typeof module !== "undefined") module.exports = { offline };
