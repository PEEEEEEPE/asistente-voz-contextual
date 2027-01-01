// El cerebro sin conexión de Lumi
const last = {};
function pick(kind, options) {
  let i = Math.floor(Math.random() * options.length);
  if (i === last[kind]) i = (i + 1) % options.length;
  return options[last[kind] = i];
}
const plain = t => t.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/[¿?¡!,]/g, " ").replace(/\s+/g, " ").trim().replace(/\.$/, "");
let secret = 0;
function offline(text, store) {
  const said = plain(text).replace(/^lumi /, "").replace(/ lumi$/, "");
  if (secret && /^\d+$/.test(said)) {
    if (+said < secret) return pick("mas", ["Más alto.", "Sube un poco."]);
    if (+said > secret) return pick("menos", ["Más bajo.", "Te pasaste."]);
    secret = 0; return pick("gana", ["¡Correcto! Ganaste.", "¡Eso! Adivinaste."]);
  }
  if (/^(hola|holi|ola|hey|buenas|que onda|que tal|saludos|hola que tal|lumi)$/.test(said))
    return pick("hola", ["¡Hola! ¿Qué tal?", "¡Hey! ¿Cómo va todo?", "¡Buenas! ¿Qué hacemos hoy?", "¡Hola, hola! Aquí estoy."]);
  if (/^(hola )?como (estas|te va)$/.test(said)) return pick("estas", ["Muy bien, ¿y tú?", "¡Con mucha energía! ¿Qué tal tu día?"]);
  if (/^(quien eres|como te llamas|cual es tu nombre|que eres|presentate)$/.test(said))
    return pick("quien", ["Soy Lumi, tu asistente.", "Me llamo Lumi.", "¡Lumi, a tus órdenes!", "Soy Lumi, aquí para ayudarte."]);
  if (/^(muchas )?gracias$/.test(said)) return pick("gracias", ["¡Con gusto!", "Para eso estoy.", "¡De nada!"]);
  if (/chiste/.test(said)) return pick("chiste", ["¿Qué le dice un bit al otro? Nos vemos en el bus.", "¿Por qué la computadora fue al médico? Tenía un virus.", "¿Qué hace una abeja en el gimnasio? Zum-ba."]);
  if (/adivinanza/.test(said)) return pick("adiv", ["Tiene agujas pero no cose. (el reloj)", "Cuanto más le quitas, más grande es. (un hoyo)"]);
  if (/dato curioso/.test(said)) return pick("dato", ["Los pulpos tienen tres corazones.", "Un día en Venus dura más que su año.", "Los tiburones existen desde antes que los árboles."]);
  if (/^(motivame|dame animos)$/.test(said)) return pick("animo", ["Un paso pequeño hoy también cuenta.", "Empieza por cinco minutos."]);
  if (/^(cara o cruz|tira una moneda)$/.test(said)) return Math.random() < .5 ? "Salió cara." : "Salió cruz.";
  if (said === "tira un dado") return "Salió " + (1 + Math.floor(Math.random() * 6)) + ".";
  if (/^(juguemos|juego|adivina el numero)$/.test(said)) { secret = 1 + Math.floor(Math.random() * 100); return "Pensé un número del 1 al 100. Adivínalo."; }
  if (/que hora es/.test(said)) return "Son las " + new Date().toLocaleTimeString("es", { hour: "numeric", minute: "2-digit" }) + ".";
  if (/que (dia|fecha) es/.test(said)) return "Hoy es " + new Date().toLocaleDateString("es", { weekday: "long", day: "numeric", month: "long" }) + ".";
  const sum = said.match(/^cuanto es ([\d\s.+\-*\/()x]+)$/);
  if (sum) try { const r = Function('"use strict";return (' + sum[1].replace(/x/g, "*") + ")")(); if (Number.isFinite(r)) return "Es " + Math.round(r * 100) / 100 + "."; } catch (e) {}
  let tasks = []; try { tasks = JSON.parse(store.getItem("tareas")) || []; } catch (e) {}
  const save = () => store.setItem("tareas", JSON.stringify(tasks));
  let m;
  if ((m = text.trim().match(/^(agrega|añade|nueva) tarea (.+)$/i))) { tasks.push(m[2]); save(); return "Anotada. Tienes " + tasks.length + "."; }
  if ((m = said.match(/^(borra|quita) tarea (\d+)$/)) && tasks[m[2] - 1]) { tasks.splice(m[2] - 1, 1); save(); return "Borrada."; }
  if (said === "mis tareas") return tasks.length ? tasks.map((t, i) => i + 1 + ". " + t).join("\n") : "No tienes tareas.";
  if (said === "ayuda") return "Sin internet: hola, quién eres, chiste, adivinanza, dato curioso, juguemos, cara o cruz, qué hora es, cuánto es 5 x 8, agrega tarea ..., mis tareas, avísame en 5 minutos.\nCon internet: pregúntame lo que quieras (toca 🔑 para poner tu clave de Groq).";
  return null;
}
if (typeof module !== "undefined") module.exports = { offline };
