# 🐜 BUG INCURSION

[![Unity](https://img.shields.io/badge/Unity-3D-black?style=flat&logo=unity)](https://unity.com/)

**BUG INCURSION** es un videojuego de acción y aventura en 3D desarrollado en Unity. La historia nos sitúa en Arizona durante el extremo verano de 1990, donde una repentina plaga de criaturas aberrantes amenaza con consumir el apacible pueblo de BlueStone.

---

## Sinopsis

> **Arizona, 10 de enero de 1990.**
> Un calor sofocante asola el estado. Mientras los noticieros atribuyen la invasión de artrópodos a las altas temperaturas, una brecha interdimensional en las profundidades del **Bosque Julia** está liberando especies aberrantes protegidas por una aterradora entidad celeste.
> 
> Te pones en la piel de **Sam Holland**, un oficial de policía de BlueStone azotado por alucinaciones y sombras retorcidas. Tras el ataque masivo de alimañas al pueblo, Sam debe adentrarse en la vegetación y descendientes oscuros para alcanzar la caverna, eliminar la aberración y sellar la grieta antes de que sea demasiado tarde.

---

## Escenas del juego

| Escena | Contenido |
| --- | --- |
| `MainMenu` | Menú panorámico del mirador al atardecer, opciones de audio y créditos. |
| `SampleScene` | Bosque Julia. Explora el terreno, recoge equipo y localiza el portal a la cueva. |
| `Cueva_1` | Mina subterránea con música propia. Enfréntate a las arañas y derrota a la araña gigante para ganar. |

Durante la partida puedes ajustar por separado la música, los efectos y el ambiente desde el menú de pausa. Si mueres, puedes reintentar la escena activa.

## Jugar en Windows

1. Descomprime la build completa en una carpeta.
2. Ejecuta el archivo `.exe` que acompaña a la carpeta `_Data`. Mantén juntos los archivos generados por Unity.
3. En el menú principal, elige **Jugar**. Usa **Configuración** para ajustar el volumen o **Salir** para cerrar el juego.

### Controles

| Entrada | Acción |
| --- | --- |
| `W`, `A`, `S`, `D` o flechas | Moverse |
| Ratón | Mirar |
| `Shift` izquierdo | Correr |
| `Espacio` | Saltar |
| `E` | Recoger un objeto |
| `1`, `2`, `3` | Seleccionar un espacio del inventario |
| Clic izquierdo | Disparar o lanzar el molotov equipado |
| `Q` | Usar el objeto seleccionado |
| `T` | Cambiar entre primera y tercera persona |
| `F` | Encender o apagar la linterna |
| `Escape` | Pausar o continuar |

## Abrir el proyecto y generar la build

El proyecto usa **Unity 6000.6.0f1**, C#, URP, Input System, Cinemachine y AI Navigation. Instala esa versión del editor desde Unity Hub y ten Git LFS disponible para descargar los recursos versionados con LFS.

```bash
git lfs install
git clone --branch feature/3D-World https://github.com/DavidNChl/Ellinas-Proyecto3D.git
cd Ellinas-Proyecto3D
git lfs pull
```

1. En Unity Hub, abre la carpeta que contiene `Assets`, `Packages` y `ProjectSettings`.
2. Abre `Assets/Scenes/MainMenu.unity` y pulsa **Play** para probar el flujo completo desde el editor.
3. Para generar el ejecutable, entra en **File → Build Profiles**, activa **Windows** y verifica el orden de las escenas: `MainMenu`, `SampleScene`, `Cueva_1`.
4. Desactiva **Development Build** para la entrega y usa **Build** o **Build And Run**. Guarda la salida en una carpeta fuera del repositorio.

## Créditos

**Equipo:** Puma Ccama David Mayer y Chambi Lorocachi David Nelson

| Recurso | Autor o proveedor | Licencia |
| --- | --- | --- |
| [Low Poly Environment – Nature Free](https://assetstore.unity.com/packages/3d/environments/low-poly-environment-nature-free-lowpoly-medieval-fantasy-series-187052) | Polytope Studio | Unity Asset Store EULA estándar |
| [AllSky Free – 10 Sky / Skybox Set](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014) | rpgwhitelock | Unity Asset Store EULA estándar |
| [Street Lamps](https://assetstore.unity.com/packages/3d/props/exterior/street-lamps-165658) | SpaceZeta | Unity Asset Store EULA estándar |
| [Mine](https://assetstore.unity.com/packages/3d/environments/dungeons/mine-92461) | Gregory Seguru | Unity Asset Store EULA estándar |
| [Fantasy Town Kit 2.0](https://kenney.nl/assets/fantasy-town-kit) | Kenney | CC0 1.0 |
| [Ground 037](https://ambientcg.com/view?id=Ground037) y [Paving Stones 070](https://ambientcg.com/view?id=PavingStones070) | ambientCG | CC0 1.0 |
| [Low Poly Character Series 1 SWAT](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-series-1-swat-404966) | CASTLE BRAVO | Unity Asset Store EULA estándar |
| [Spider Infestation Pack](https://assetstore.unity.com/packages/3d/characters/animals/insects/spider-infestation-pack-30616) | Lamoot’s Game Art | Unity Asset Store EULA estándar |
| [Horror Elements](https://marketplace.unity.com/packages/audio/sound-fx/horror-elements-112021), pistas `SR_Piano_room` y `SR_We_are_safe` | Anthon | Unity Asset Store EULA estándar |

Agradecemos a los autores de los modelos, animaciones, pistas musicales y efectos de sonido de terceros incorporados al juego.
