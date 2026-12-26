# Asistente de Voz Contextual para Windows

Asistente personal desarrollado en Python que captura el texto seleccionado en pantalla y ejecuta acciones mediante comandos de voz.

## Características
- **Captura inteligente:** Copia automáticamente lo que marques con el cursor al activarse (`F8`).
- **Búsqueda rápida:** Busca texto seleccionado en Google o YouTube con la voz.
- **Traducción instantánea:** Envía el texto marcado directo a Google Translate.
- **Notas rápidas:** Guarda fragmentos de texto en un archivo local (`notas_asistente.txt`).
- **Control de aplicaciones:** Abre herramientas del sistema mediante comandos de voz.

## Instalación
1. Clona este repositorio o descarga el ZIP.
2. Instala las dependencias:
   ```bash
   pip install --user -r requirements.txt
   ```
3. Ejecuta el script:
   ```bash
   python asistente_voz.py
   ```
