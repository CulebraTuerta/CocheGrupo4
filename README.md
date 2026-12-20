# NeuroDrive

Juego de conducción 2D desarrollado en Unity por el Grupo 4. El objetivo es cruzar la meta dentro del carril, recoger trofeos y evitar obstáculos. Cada recorrido registra tu tiempo, las salidas de pista, los trofeos y los choques.

## Cómo ejecutar el juego

Puedes jugar sin instalar Unity. Si descargas el proyecto desde GitHub, usa **Code → Download ZIP** y descomprime el archivo completo antes de abrir el juego.

### Windows

1. Abre [Ejecutables/Windows](Ejecutables/Windows/).
2. Haz doble clic en **NeuroDrive.exe**.

Mantén el ejecutable junto a las carpetas y archivos que lo acompañan. Si quieres mover el juego a otro equipo, copia la carpeta `Windows` completa.

### MacOS

1. Abre [Ejecutables/macOS](Ejecutables/macOS/) en Finder.
2. Mover la aplicación a la carpeta Aplicaciones.
3. Haz doble clic en **NeuroDrive**. Finder puede ocultar la extensión `.app`. El juego se abre en pantalla completa.

4. Si macOS indica que la aplicación está dañada, abrir Terminal y ejecutar **xattr -dr com.apple.quarantine**, dejando un espacio al final.

5. Arrastrar la aplicación a la Terminal y presionar Enter.

La direccion en la terminal deberia verse algo asi... *xattr -dr com.apple.quarantine "/Applications/NeuroDrive.app"*


## Cómo jugar

1. En el menú principal, abre **Configuración**, elige una dificultad y pulsa **Guardar**. Para empezar, prueba **Iniciación** con su carril ancho. **Intermedio** añade curvas más marcadas y **Avanzado** combina un carril estrecho con mayor velocidad.
2. Pulsa **Jugar**. Usa las flechas del teclado para mover el coche en la dirección que ves en pantalla. Combina dos flechas para avanzar en diagonal.
3. Suelta las teclas antes de las curvas. El coche conserva inercia y tarda un poco en detenerse. Usa pulsaciones cortas para corregir la trayectoria.
4. Recoge los trofeos y esquiva los obstáculos. Cruza la meta **dentro del carril y en el sentido del recorrido** para completar la pista.
5. Revisa el resumen y pulsa **Siguiente pista** para continuar o **Salir** para volver al menú.

### Controles durante la partida

| Control | Función |
| --- | --- |
| ← ↑ ↓ → | Desplazan el coche hacia la izquierda, arriba, abajo o derecha. |
| C | Ajusta la resistencia al movimiento. Un valor mayor reduce la velocidad y hace que el coche se detenga antes al soltar las flechas. |
| Espejo | Invierte la pista horizontalmente y reinicia el intento. |
| Reiniciar | Vuelve al inicio de la pista actual y pone los contadores a cero. |
| Música | Activa o desactiva la música. |
| Salir | Regresa al menú principal. |

Para practicar la respuesta del coche, abre **Demo de admitancia** desde el icono de la onda en el menú principal.

Para **cerrar el juego**, vuelve al menú principal y pulsa el botón de encendido ⏻ de la esquina superior izquierda. También puedes usar **Alt + F4** en Windows o **⌘ + Q** en macOS.


## Video demostrativo

En el siguiente video se muestra el funcionamiento de NeuroDrive, sus principales características y la dinámica de conducción durante una partida.

▶️ [Ver video demostrativo de NeuroDrive en Google Drive](https://drive.google.com/file/d/1OQtMjdVkEFY2dIa9WTlCQ8sxYDa0ImSz/view?usp=sharing)

## Abrir el proyecto en Unity

En Unity Hub, añade la carpeta raíz que contiene `Assets`, `Packages` y `ProjectSettings`. Usa Unity **6000.3.9f1**, abre `Assets/Scenes/MainMenu.unity` y pulsa **Play**.
