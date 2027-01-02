# Firmar Lumi para Windows

El .exe todavía no tiene firma de Windows, así que SmartScreen puede avisar al abrirlo.
Opción gratis para proyectos de código abierto: [SignPath Foundation](https://signpath.org/terms).

## Lo que pide (lo debe hacer el dueño del repositorio)
1. Añadir una licencia de código abierto aprobada por la OSI (el repo aún no tiene; por ejemplo MIT).
2. Activar la verificación en dos pasos en GitHub y en SignPath.
3. Poner en el README una sección "Code signing policy" con los responsables y la privacidad.
4. Tener la app ya publicada y solicitar el certificado en https://signpath.org/

## Ten en cuenta
- El editor que aparecerá es "SignPath Foundation", no tu nombre.
- Revisan la reputación del proyecto: uno nuevo puede ser rechazado.
- Si lo aprueban, falta añadir el paso de firma en `.github/workflows/build.yml`, antes del comprobante y la publicación.
