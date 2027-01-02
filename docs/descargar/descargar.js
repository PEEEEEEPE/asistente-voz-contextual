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

// Movimiento al bajar (se omite si el sistema pide menos animación)
const calma = matchMedia("(prefers-reduced-motion: reduce)").matches;
const pasos = [...document.querySelectorAll(".paso")], capas = document.querySelectorAll(".pila img");

// La captura fija cambia según la función que estás leyendo
const mirar = new IntersectionObserver(entradas => entradas.forEach(e => {
  if (e.isIntersecting) capas.forEach((img, i) => img.classList.toggle("ve", i === pasos.indexOf(e.target)));
}), { rootMargin: "-50% 0px -50% 0px" });
pasos.forEach(p => mirar.observe(p));

if (!calma) {
  const entra = new IntersectionObserver(entradas => entradas.forEach(e => {
    if (e.isIntersecting) { e.target.classList.remove("espera"); entra.unobserve(e.target); }
  }), { threshold: 0.08 });
  pasos.concat([...document.querySelectorAll(".descarga")]).forEach(el => {
    el.classList.add("aparece");
    if (el.getBoundingClientRect().top > innerHeight) { el.classList.add("espera"); entra.observe(el); }
  });
  // La primera captura se endereza conforme bajas
  const vitrina = document.getElementById("vitrina");
  const inclinar = () => {
    const falta = Math.max(0, 1 - scrollY / (innerHeight * 0.7));
    vitrina.style.transform = "perspective(1400px) rotateX(" + falta * 9 + "deg) scale(" + (1 - falta * 0.04) + ")";
  };
  addEventListener("scroll", inclinar, { passive: true });
  inclinar();
}
