import time
import urllib.parse
import webbrowser
import os
import subprocess
import speech_recognition as sr
import pyttsx3
import pyautogui
import pyperclip
import keyboard

# Configuración inicial de voz
engine = pyttsx3.init()
engine.setProperty('rate', 165)  # Velocidad al hablar

def hablar(texto):
    """Reproduce la respuesta por voz y la muestra en consola."""
    print(f"[Asistente]: {texto}")
    engine.say(texto)
    engine.runAndWait()

def capturar_seleccion():
    """Simula Ctrl+C para copiar lo que el usuario marcó con el mouse."""
    pyperclip.copy("")
    time.sleep(0.1)
    pyautogui.hotkey('ctrl', 'c')
    time.sleep(0.2)
    return pyperclip.paste().strip()

def escuchar_orden():
    """Escucha el micrófono y convierte la voz a texto en español."""
    reconocedor = sr.Recognizer()
    with sr.Microphone() as source:
        print("\n[Escuchando...] Di tu instrucción ahora.")
        reconocedor.adjust_for_ambient_noise(source, duration=0.4)
        try:
            audio = reconocedor.listen(source, timeout=5, phrase_time_limit=7)
            orden = reconocedor.recognize_google(audio, language="es-ES")
            print(f"[Tú]: {orden}")
            return orden.lower()
        except sr.WaitTimeoutError:
            hablar("No escuché ninguna orden.")
        except sr.UnknownValueError:
            hablar("No entendí lo que dijiste.")
        except sr.RequestError:
            hablar("Error de conexión con el servicio de voz.")
        return ""

def procesar_comando(orden, texto_seleccionado):
    """Analiza la instrucción de voz y actúa sobre el texto marcado o el sistema."""
    if not orden:
        return

    # --- ACCIONES CON TEXTO SELECCIONADO ---
    if "google" in orden or "busca esto" in orden or "investiga" in orden:
        if texto_seleccionado:
            hablar("Buscando en Google.")
            query = urllib.parse.quote(texto_seleccionado)
            webbrowser.open(f"https://www.google.com/search?q={query}")
        else:
            hablar("No marcaste ningún texto para buscar.")

    elif "youtube" in orden:
        if texto_seleccionado:
            hablar("Buscando en YouTube.")
            query = urllib.parse.quote(texto_seleccionado)
            webbrowser.open(f"https://www.youtube.com/results?search_query={query}")
        else:
            hablar("No seleccionaste nada para buscar en YouTube.")

    elif "traduce" in orden or "traducir" in orden:
        if texto_seleccionado:
            hablar("Abriendo traductor.")
            query = urllib.parse.quote(texto_seleccionado)
            webbrowser.open(f"https://translate.google.com/?sl=auto&tl=es&text={query}&op=translate")
        else:
            hablar("Marca primero el texto que quieres traducir.")

    elif "guarda" in orden or "anota" in orden or "nota" in orden:
        if texto_seleccionado:
            with open("notas_asistente.txt", "a", encoding="utf-8") as archivo:
                archivo.write(f"- {texto_seleccionado}\n")
            hablar("Texto guardado en tus notas.")
        else:
            hablar("No hay texto seleccionado para guardar.")

    elif "abre el enlace" in orden or "ve a esta página" in orden:
        if texto_seleccionado.startswith("http"):
            hablar("Abriendo enlace.")
            webbrowser.open(texto_seleccionado)
        else:
            hablar("Lo que marcaste no parece ser un enlace web válido.")

    # --- ACCIONES GENERALES (SIN NECESIDAD DE MARCAR TEXTO) ---
    elif "bloc de notas" in orden:
        hablar("Abriendo bloc de notas.")
        subprocess.Popen(["notepad.exe"])

    elif "calculadora" in orden:
        hablar("Abriendo calculadora.")
        subprocess.Popen(["calc.exe"])

    elif "apagar asistente" in orden or "salir" in orden:
        hablar("Cerrando asistente. Hasta luego.")
        os._exit(0)

    else:
        hablar("No reconozco ese comando todavía.")

def iniciar():
    print("=== Asistente de Voz v1.0 iniciado ===")
    print("1. Marca cualquier texto con el mouse.")
    print("2. Presiona [F8] y di tu orden (ej. 'Busca esto en Google', 'Traduce esto', 'Guarda esto').")
    print("3. Di 'Salir' o 'Apagar asistente' para cerrar.\n")
    hablar("Asistente listo. Presiona F8 cuando me necesites.")

    while True:
        keyboard.wait('f8')
        texto_marcado = capturar_seleccion()
        if texto_marcado:
            print(f"[Texto capturado]: '{texto_marcado[:60]}...'")
        
        orden = escuchar_orden()
        procesar_comando(orden, texto_marcado)
        time.sleep(0.5)

if __name__ == "__main__":
    iniciar()
