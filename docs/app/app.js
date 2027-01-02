const $ = id => document.getElementById(id);
let voice = false;
function say(text, me) {
  const p = document.createElement("p"); p.textContent = text; if (me) p.className = "yo"; $("m").append(p); p.scrollIntoView();
  if (!me && voice && "speechSynthesis" in window) { const u = new SpeechSynthesisUtterance(text); u.lang = "es"; speechSynthesis.cancel(); speechSynthesis.speak(u); }
}
// Tapa claves, tarjetas y teléfonos antes de enviar, y los devuelve en la respuesta
const SECRET = /gsk_\w{10,}|sk-[\w-]{16,}|gh[pousr]_\w{20,}|(?<=(?:contraseña|password|clave)\s*[:=]\s*)\S+|\b(?:\d[ -]?){12,18}\d\b|(?<![\w/])(?:\+\d{1,3}[ -]?)?\b\d{4}[ -]?\d{4}\b(?![\w/])/gi;
const past = [];
async function ask(text) {
  const key = localStorage.getItem("clave");
  if (!navigator.onLine) return "Estoy sin internet. Escribe \"ayuda\" para ver lo que puedo hacer así.";
  if (!key) return "Para eso necesito la IA: toca 🔑 (es gratis).";
  const hidden = [];
  const hide = t => t.replace(SECRET, m => /^(19|20)\d\d[ -]?(19|20)\d\d$/.test(m) ? m : "[OCULTO" + hidden.push(m) + "]");
  const messages = [{ role: "system", content: "Te llamas Lumi, una asistente de estudio y trabajo. Responde en español claro, en texto plano. Sé breve en preguntas simples; si piden explicación o pasos, explica en orden y con un ejemplo. Si no sabes algo, dilo. Hoy es " + new Date().toLocaleDateString("es") + "." },
    ...past.map(m => ({ role: m.role, content: hide(m.content) })), { role: "user", content: hide(text.slice(0, 6000)) }];
  let r;
  for (const model of ["openai/gpt-oss-120b", "openai/gpt-oss-20b"]) {
    r = await fetch("https://api.groq.com/openai/v1/chat/completions", { method: "POST",
      headers: { "Content-Type": "application/json", Authorization: "Bearer " + key },
      body: JSON.stringify({ model, messages }) });
    if (r.ok || (r.status !== 429 && r.status !== 404 && r.status < 500)) break;
  }
  if (!r.ok) return r.status === 401 ? "La clave no sirve. Toca 🔑." : r.status === 429 ? "Llegaste al límite gratis. Espera un rato." : "La IA no respondió (error " + r.status + ").";
  const answer = (await r.json()).choices[0].message.content.replace(/\[OCULTO(\d+)\]/g, (m, n) => hidden[n - 1] ?? m);
  past.push({ role: "user", content: text.slice(0, 1500) }, { role: "assistant", content: answer.slice(0, 1500) });
  while (past.length > 2 && (past.length > 16 || past.reduce((n, m) => n + m.content.length, 0) > 6000)) past.splice(0, 2);
  return answer;
}
async function send() {
  const text = $("q").value.trim(); if (!text) return;
  $("q").value = ""; say(text, true);
  const timer = text.match(/^(?:av[ií]same|recu[eé]rdame) en (\d+) minutos?$/i);
  if (timer) { setTimeout(() => say("⏰ ¡Ya pasó el tiempo!"), timer[1] * 60000); return say("Te aviso. Deja la app abierta."); }
  try { say(offline(text, localStorage) ?? await ask(text)); } catch (e) { say("No pude conectar."); }
}
for (const [label, start] of [["Resumir", "Resume: "], ["Explicar", "Explica fácil: "], ["Corregir", "Corrige la ortografía: "], ["Preguntas de repaso", "Hazme preguntas de repaso sobre: "], ["Promedio", "promedio de "], ["Nueva tarea", "agrega tarea "]]) {
  const b = document.createElement("button"); b.textContent = label;
  b.onclick = () => { $("q").value = start; $("q").focus(); };
  $("chips").append(b);
}
$("send").onclick = () => { voice = false; send(); };
$("q").onkeydown = e => { if (e.key === "Enter") { voice = false; send(); } };
// Conectar en un paso: toma la clave copiada; si no hay, abre la página de Groq
const isKey = k => /^gsk_[A-Za-z0-9]{20,}$/.test(k);
async function connect(key) {
  const r = await fetch("https://api.groq.com/openai/v1/models", { headers: { Authorization: "Bearer " + key } }).catch(() => null);
  if (!r || !r.ok) return say(r && r.status === 401 ? "Groq no aceptó esa clave. Crea una nueva." : "No pude comprobar la clave. Revisa tu internet.");
  localStorage.setItem("clave", key); say("¡Listo! La IA quedó conectada.");
}
$("key").onclick = async () => {
  if (localStorage.getItem("clave")) { if (confirm("¿Borrar tu clave de este teléfono?")) { localStorage.removeItem("clave"); past.length = 0; say("Clave borrada."); } return; }
  let k = ""; try { k = (await navigator.clipboard.readText()).trim(); } catch (e) {}
  if (isKey(k)) return connect(k);
  k = prompt("Pega tu clave de Groq. Si no tienes, deja vacío y pulsa Aceptar para crearla gratis.");
  if (k === null) return;
  k = k.trim();
  if (!k) { window.open("https://console.groq.com/keys", "_blank", "noopener"); return say("Crea la clave, cópiala, vuelve aquí y toca 🔑."); }
  isKey(k) ? connect(k) : say("Eso no parece una clave de Groq (empieza con gsk_).");
};
const Rec = window.SpeechRecognition || window.webkitSpeechRecognition;
if (Rec) { $("mic").hidden = false; $("mic").onclick = () => { const r = new Rec(); r.lang = "es"; r.onresult = e => { $("q").value = e.results[0][0].transcript; voice = true; send(); }; r.onerror = () => say("No te escuché. El micrófono necesita internet y permiso."); r.start(); }; }
if ("serviceWorker" in navigator) navigator.serviceWorker.register("sw.js");
say(pick("inicio", ["¡Hola! Soy Lumi. Escribe \"ayuda\".", "¡Hey! Aquí Lumi. ¿Qué hacemos?"]));
