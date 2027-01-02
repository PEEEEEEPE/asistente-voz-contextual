// Muestra la versión y la huella que publica GitHub
fetch("https://api.github.com/repos/PEEEEEEPE/asistente-voz-contextual/releases/latest")
  .then(r => r.ok ? r.json() : Promise.reject())
  .then(release => {
    const exe = release.assets.find(a => a.name === "AsistentePC.exe");
    if (!exe) return;
    document.getElementById("version").textContent = "Versión " + release.tag_name.replace("v", "") + " · " + Math.round(exe.size / 1048576) + " MB";
    if (exe.digest) document.getElementById("huella").textContent = exe.digest.replace("sha256:", "");
  })
  .catch(() => {});

// Lumi baja contigo: camina de un espacio libre a otro y cambia de gesto
const robot = document.getElementById("robot");
const paradas = [...document.querySelectorAll(".parada")];
const angosta = matchMedia("(max-width: 900px)");
const limitar = (v, a, b) => Math.max(a, Math.min(b, v));
let animado = true, x = null, y = 0, s = 1;

function destino() {
  const ancho = robot.offsetWidth, alto = robot.offsetHeight, vh = innerHeight;
  if (angosta.matches) {
    // teléfono: ocupa el hueco que se vea; si no hay ninguno, camina en una esquina
    for (let i = 0; i < paradas.length; i++) {
      const r = paradas[i].querySelector(".hueco").getBoundingClientRect();
      const cy = r.top + r.height / 2;
      if (cy > 100 && cy < vh - 60) return { x: r.left + r.width / 2 - ancho / 2, y: cy - alto / 2, s: Math.min(1, r.height / alto), pose: paradas[i].dataset.pose };
    }
    let i = 0;
    while (i < paradas.length - 1 && paradas[i + 1].getBoundingClientRect().top < vh / 2) i++;
    const s = 0.34, cx = i % 2 ? 40 : innerWidth - 40;
    return { x: cx - ancho / 2, y: vh - alto * s / 2 - 8 - alto / 2, s, pose: paradas[i].dataset.pose };
  }
  const entrada = vh * 0.95;
  let i = 0;
  while (i < paradas.length - 1 && paradas[i + 1].getBoundingClientRect().top < entrada) i++;
  const a = paradas[Math.max(0, i - 1)].dataset, b = paradas[i].dataset;
  const avance = i === 0 ? 1 : limitar((entrada - paradas[i].getBoundingClientRect().top) / (vh * 0.75), 0, 1);
  const suave = avance * avance * (3 - 2 * avance);
  const valor = k => Number(a[k]) + (Number(b[k]) - Number(a[k])) * suave;
  let py = vh * valor("y") / 100 - alto / 2;
  py += Math.min(0, paradas[paradas.length - 1].getBoundingClientRect().bottom - vh * 0.85);
  return { x: innerWidth * valor("x") / 100 - ancho / 2, y: py, s: Math.min(valor("t"), (vh - 90) / (alto || 1)), pose: avance > 0.5 ? b.pose : a.pose };
}

// Cada cuadro se acerca un poco al destino: así se le ve caminar
function cuadro() {
  if (animado) {
    const d = destino();
    if (x === null) { x = d.x; y = d.y; s = d.s; }
    const dx = d.x - x, dy = d.y - y;
    x += dx * 0.07; y += dy * 0.07; s += (d.s - s) * 0.07;
    const camina = Math.hypot(dx, dy) > 14;
    robot.classList.toggle("camina", camina);
    robot.style.transform = "translate(" + x + "px," + y + "px) scale(" + s + ") rotate(" + limitar(dx / 30, -9, 9) + "deg)";
    robot.dataset.pose = camina ? "hola" : d.pose;
  }
  requestAnimationFrame(cuadro);
}

// Títulos, tarjetas y ejemplos se animan cuando entran en pantalla
const vigia = new IntersectionObserver(lista => lista.forEach(e => {
  e.target.classList.toggle("activa", e.isIntersecting);
  if (e.isIntersecting) e.target.querySelectorAll(".teclea").forEach(teclear);
}), { threshold: 0.35 });
document.querySelectorAll(".carta, h2, h1").forEach(n => vigia.observe(n));

function teclear(n) {
  clearInterval(n.reloj);
  const texto = n.dataset.texto;
  if (!animado) { n.textContent = texto; return; }
  let i = 0;
  n.reloj = setInterval(() => { n.textContent = texto.slice(0, ++i); if (i >= texto.length) clearInterval(n.reloj); }, 45);
}

// Lumi camina siempre; quien lo prefiera puede pausar las animaciones
const boton = document.getElementById("animar");
function estado() {
  // sin animaciones, Lumi se queda quieta en la portada
  const portada = paradas[0];
  if (!animado) portada.insertBefore(robot, portada.querySelector(".hueco"));
  else if (robot.parentElement !== document.body) document.body.insertBefore(robot, portada);
  document.documentElement.classList.toggle("animado", animado);
  document.documentElement.classList.toggle("quieto", !animado);
  boton.textContent = animado ? "⏸ Pausar animaciones" : "▶ Activar animaciones";
  if (!animado) { robot.style.transform = ""; document.querySelectorAll(".teclea").forEach(teclear); }
}
boton.addEventListener("click", () => { animado = !animado; x = null; estado(); document.querySelectorAll(".carta.activa .teclea").forEach(teclear); });

// Los ojos siguen el puntero
addEventListener("pointermove", e => {
  const r = robot.getBoundingClientRect(), limite = v => limitar(v, -1, 1);
  robot.querySelector(".cara").style.transform = "translate(" + limite((e.clientX - r.left - r.width / 2) / 400) * 9 + "px," + limite((e.clientY - r.top - r.height / 3) / 400) * 7 + "px)";
}, { passive: true });
estado();
cuadro();
