async function back(){const k=location.hash.slice(1);if(!/^apc-[0-9a-f]{16}$/.test(k))return alert("Abre esta página desde el aviso.");
try{await fetch("https://ntfy.sh/"+k+"-pc",{method:"POST",body:"volver"});document.getElementById("c").className="out"}catch(e){alert("Sin conexión")}}
document.getElementById("volver").onclick=back;
