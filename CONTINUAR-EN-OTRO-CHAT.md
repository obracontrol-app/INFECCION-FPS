# INFECCIÓN FPS — handoff para continuar en otro chat

Copiá el texto siguiente en un chat nuevo para retomar sin volver a explicar el proyecto.

---

Retomemos el desarrollo de **INFECCIÓN FPS** sin empezar de cero.

**Repositorio:** https://github.com/obracontrol-app/INFECCION-FPS  
**Rama de trabajo:** `unity-mobile-production`  
**Rama web antigua:** `main` (no usar como entrega final).

**Objetivo:** FPS móvil de supervivencia militar con infectados, visual realista cercano a Call of Duty Mobile, controles táctiles, descarga gratuita y monetización cosmética futura. No usar modelos, sonidos, mapas ni marcas extraídos de Call of Duty/PUBG; usar recursos con licencia adecuada.

**Dispositivo objetivo:** Motorola G72, Android 13.

**Lo que ya está en el repositorio:**
- Proyecto Unity 6.3 LTS con URP, AI Navigation y uGUI.
- Movimiento FPS, cámara, correr, agacharse y salto.
- Joystick táctil, mirada táctil, disparo mantenido, correr mantenido.
- Rifle: disparo, raycast, munición y recarga.
- Vida del jugador, daño/muerte de infectados, persecución NavMesh y oleadas.
- Generador de escena Operation Zero.
- Integración preparada para prefabs licenciados:
  - `Assets/Resources/Characters/Infected/Infected_Character.prefab`
  - `Assets/Resources/Weapons/FirstPersonRifle.prefab`
  - `Assets/Resources/Environments/OperationZero_Environment.prefab`
- Script de compilación Android ARM64: `Assets/Scripts/Editor/AndroidBuild.cs`.
- Workflow manual de GitHub Actions: `.github/workflows/android-apk.yml`.
- Documentos: `README-UNITY.md`, `ART-INTEGRATION-AND-ANDROID-RELEASE.md`, `DEVELOPMENT-STATUS.md`.

**Estado real al último avance:**
- El código y los preparativos de compilación están guardados en GitHub.
- Los modelos 3D profesionales y animaciones aún NO están importados.
- La escena Unity no se ha abierto/compilado en Unity Editor en esta sesión.
- No existe todavía un APK validado.
- No se ha probado la instalación ni el rendimiento en el Motorola G72.
- El workflow de APK necesita configurar el secreto `UNITY_LICENSE` en GitHub Actions y ejecutar una compilación exitosa.
- El prototipo web de `main` no representa la versión final y no debe presentarse como APK.

**Prioridades, en este orden:**
1. Revisar y corregir el proyecto Unity y el script de build.
2. Importar modelos 3D profesionales licenciados de soldado, infectados, rifle y escenario PBR; configurar rigs, Animator y materiales URP.
3. Generar escena, bakear NavMesh y probar todo el loop de juego.
4. Configurar `UNITY_LICENSE` y ejecutar el workflow de APK.
5. Instalar/probar APK en Motorola G72, corregir fallos y recién entonces entregar el enlace de descarga del artefacto APK.
6. No afirmar que está terminado ni entregar links de APK hasta que el artefacto exista y haya sido comprobado.

El usuario quiere avances concretos y que se trabaje hacia una versión jugable, sin volver a preguntarle cosas ya definidas ni reiniciar el proyecto. No prometer trabajo en segundo plano ni entrega automática futura.
