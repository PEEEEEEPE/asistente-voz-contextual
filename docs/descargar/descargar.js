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
