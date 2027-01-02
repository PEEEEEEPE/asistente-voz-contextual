const $=id=>document.getElementById(id);
let chat=[];try{chat=JSON.parse(localStorage.getItem("chat"))||[]}catch(e){}
let photo=null, busy=false;
// Tapa claves, tarjetas y teléfonos antes de enviar
const SECRET=/gsk_\w{10,}|sk-[\w-]{16,}|gh[pousr]_\w{20,}|(?<=(?:contraseña|password|clave)\s*[:=]\s*)\S+|\b(?:\d[ -]?){12,18}\d\b|(?<![\w/])(?:\+\d{1,3}[ -]?)?\b\d{4}[ -]?\d{4}\b(?![\w/])/gi;
const hide=t=>t.replace(SECRET,"[OCULTO]");
function say(text,me,time,old){time=time||new Date().toLocaleTimeString("es",{hour:"2-digit",minute:"2-digit"});
const p=document.createElement("p"),t=document.createElement("small");p.textContent=text;t.textContent=time;p.append(t);if(me)p.className="yo";$("m").append(p);p.scrollIntoView();
if(!old){chat.push({text,me,time});chat=chat.slice(-60);try{localStorage.setItem("chat",JSON.stringify(chat))}catch(e){}}}
function key(){let k=localStorage.getItem("clave");if(!k){k=(prompt("Pega tu clave de Groq (solo se guarda en este teléfono)")||"").trim();if(k)localStorage.setItem("clave",k)}return k}
$("img").onchange=e=>{const file=e.target.files[0];if(!file)return;const i=new Image();i.onload=()=>{const k=Math.min(1,1280/Math.max(i.width,i.height)),c=document.createElement("canvas");
c.width=i.width*k;c.height=i.height*k;c.getContext("2d").drawImage(i,0,0,c.width,c.height);photo=c.toDataURL("image/jpeg",.75);say("📷 Foto lista. Escribe tu pregunta.",true)};i.src=URL.createObjectURL(file)};
async function send(){const text=$("q").value.trim();if(busy||(!text&&!photo))return;const k=key();if(!k)return;
busy=true;$("q").value="";say(text||"Explica la foto",true);$("f").classList.add("t");$("st").textContent="escribiendo...";
const history=chat.slice(-21,-1).map(x=>({role:x.me?"user":"assistant",content:hide(x.text)}));
const question=hide(text||"Explícame esta foto");
const content=photo?[{type:"text",text:question},{type:"image_url",image_url:{url:photo}}]:question;
try{const ask=model=>fetch("https://api.groq.com/openai/v1/chat/completions",{method:"POST",headers:{"Content-Type":"application/json",Authorization:"Bearer "+k},
body:JSON.stringify({model,max_tokens:2500,messages:[{role:"system",content:"Eres Mi IA, un tutor paciente. Responde en español, claro, sin tablas ni símbolos de formato. En tareas, explica paso a paso para que se entienda. Antes de responder, piensa bien qué pide y revisa tus cálculos. Adapta la explicación a lo que la persona demuestra saber y usa un ejemplo cuando ayude. Si la pregunta es ambigua, pide el dato que falta. Termina los temas difíciles con una pregunta corta para comprobar que se entendió. Fecha actual: "+new Date().toLocaleDateString("es")+". No tienes internet: si algo puede haber cambiado, avísalo. Si no sabes algo, dilo."},...history,{role:"user",content}]})});
let r=await ask(photo?"qwen/qwen3.8-27b":"openai/gpt-oss-120b");
if(r.status===429&&!photo)r=await ask("openai/gpt-oss-20b");
if(r.status===401){localStorage.removeItem("clave");throw new Error("La clave no sirve. Vuelve a enviar y pega la correcta.")}
if(!r.ok)throw new Error(r.status===429?"Llegaste al límite. Espera un rato.":"Error "+r.status);
const a=(await r.json()).choices[0].message.content.replace(/<think>[\s\S]*?(<\/think>|$)/g,"").trim();
say(a)}
catch(e){say(e.message||"Sin conexión")}
photo=null;$("img").value="";busy=false;$("f").classList.remove("t");$("st").textContent="en línea"}
$("s").onclick=send;$("q").onkeydown=e=>{if(e.key==="Enter")send()};
$("del").onclick=()=>{if(confirm("¿Borrar el chat?")){localStorage.removeItem("chat");location.reload()}};
if(chat.length)chat.forEach(x=>say(x.text,x.me,x.time,true));else say("¡Hola! ¿Con qué tarea te ayudo?");
$("pick").onkeydown=e=>{if(e.key==="Enter")e.target.click()};
