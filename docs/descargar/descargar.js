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

// Lumi te acompaña al bajar: viaja entre secciones y cambia de gesto
const robot = document.getElementById("robot");
const paradas = [...document.querySelectorAll(".parada")];
const quieto = matchMedia("(max-width: 900px), (prefers-reduced-motion: reduce)");
const portada = paradas[0];

// En el teléfono y sin animaciones, el robot queda quieto en la portada
function acomodar() {
  if (quieto.matches) { if (robot.parentElement !== portada) portada.insertBefore(robot, portada.querySelector(".intro")); robot.dataset.pose = "hola"; }
  else { if (robot.parentElement !== document.body) document.body.insertBefore(robot, portada); mover(); }
}

function mover() {
  if (quieto.matches) return;
  // dónde estamos entre una parada y la siguiente
  const entrada = innerHeight * 0.95; // empieza a moverse antes de que llegue el título
  let i = 0;
  while (i < paradas.length - 1 && paradas[i + 1].getBoundingClientRect().top < entrada) i++;
  const a = paradas[Math.max(0, i - 1)].dataset, b = paradas[i].dataset;
  const avance = i === 0 ? 1 : Math.min(1, Math.max(0, (entrada - paradas[i].getBoundingClientRect().top) / (innerHeight * 0.6)));
  const suave = avance * avance * (3 - 2 * avance);
  const valor = k => Number(a[k]) + (Number(b[k]) - Number(a[k])) * suave;
  const escala = Math.min(valor("t"), (innerHeight - 90) / (robot.offsetHeight || 1));
  const x = innerWidth * valor("x") / 100 - robot.offsetWidth / 2;
  let y = innerHeight * valor("y") / 100 - robot.offsetHeight / 2;
  // se queda con la sección final en vez de tapar el pie
  y += Math.min(0, paradas[paradas.length - 1].getBoundingClientRect().bottom - innerHeight * 0.85);
  robot.style.transform = "translate(" + x + "px," + y + "px) scale(" + escala + ")";
  robot.dataset.pose = avance > 0.5 ? b.pose : a.pose;
}

// Los ojos siguen el puntero
addEventListener("pointermove", e => {
  const r = robot.getBoundingClientRect(), limite = v => Math.max(-1, Math.min(1, v));
  robot.querySelector(".cara").style.transform = "translate(" + limite((e.clientX - r.left - r.width / 2) / 400) * 9 + "px," + limite((e.clientY - r.top - r.height / 3) / 400) * 7 + "px)";
}, { passive: true });
addEventListener("scroll", mover, { passive: true });
addEventListener("resize", acomodar);
acomodar();
