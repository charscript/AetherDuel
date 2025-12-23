# Project Aether Duel: Documento de Inicio y Hoja de Ruta

**Versión:** 0.1 (Fase de Cimentación)
**Contexto:** Este documento define los primeros pasos para el desarrollo de "Project Aether Duel", un RPG por turnos con estética HD-2D en Unity. El proyecto ha sido creado utilizando el **Template Universal 3D (URP)**.
**Objetivo de la Fase 0.1:** Establecer la arquitectura base del proyecto, implementar el núcleo determinista del combate en C# puro y realizar la integración inicial con Unity mediante VContainer.

---

## 1. Arquitectura del Sistema

Como ingeniero líder, seguirás los principios de **desacoplamiento**, **testabilidad** y **determinismo**. La arquitectura se basará en los siguientes pilares:

### 1.1. Separación de Lógica (Modelo) y Vista (View)
-   **Core (Modelo):** Toda la lógica del juego (combate, estado, cálculos) debe residir en una asamblea de C# puro (`AetherDuel.Core`), sin dependencias de `UnityEngine` o `UnityEditor`. Esto es crucial para permitir la simulación en servidor y pruebas unitarias.
-   **View (Vista):** Los componentes que dependen de Unity (MonoBehaviours, UI, renderizado) residirán en asambleas separadas (`AetherDuel.View`, `AetherDuel.UI`) y se comunicarán con el Core solo a través de **interfaces y eventos**.

### 1.2. Inyección de Dependencias (DI)
-   Utilizaremos **VContainer** como el framework de DI.
-   **GameLifetimeScope:** Un scope global para servicios que persisten durante toda la ejecución (gestión de recursos, red, audio global).
-   **SceneLifetimeScope (ej. BattleLifetimeScope):** Scopes específicos por escena para dependencias que solo existen en un contexto particular (motor de combate, UI de batalla).

### 1.3. Motor de Combate Determinista
-   El sistema de combate debe ser completamente reproducible a partir de un estado inicial y una lista de comandos.
-   Se utilizará una **semilla (seed)** para inicializar un generador de números aleatorios (RNG) aislado.
-   Se aplicará el **Patrón Command** para encapsular todas las acciones de los jugadores y permitir la implementación de sistemas de *replay* y *undo/redo*.

---

## 2. Hoja de Ruta y Tareas (Para la IA)

A continuación, se detallan las tareas a ejecutar por la IA en iteraciones. Cada tarea debe ser completada y verificada antes de pasar a la siguiente.

### **Iteración 1: Configuración del Entorno y Estructura**

**Objetivo:** Preparar el proyecto de Unity para un desarrollo ordenado y escalable.

1.  **Organización de Carpetas:**
    -   En la carpeta `Assets`, crea una nueva carpeta raíz llamada `_Project`.
    -   Dentro de `_Project`, crea la siguiente estructura:
        -   `Art/Sprites`
        -   `Art/Materials`
        -   `Art/Shaders`
        -   `Audio/Music`
        -   `Audio/SFX`
        -   `Code/Core/Combat` (Para C# puro)
        -   `Code/View/Battle` (Para MonoBehaviours)
        -   `Code/UI`
        -   `Scenes/Battle`
        -   `Settings`
2.  **Definiciones de Asamblea (Assembly Definitions):**
    -   Crea un archivo `.asmdef` en `Assets/_Project/Code/Core` llamado `AetherDuel.Core`. **Asegúrate de que no tenga referencias a Unity**.
    -   Crea un archivo `.asmdef` en `Assets/_Project/Code/View` llamado `AetherDuel.View`. Añade una referencia a `AetherDuel.Core`.
3.  **Instalación de VContainer:**
    -   Importa el paquete VContainer en el proyecto.
4.  **Creación del GameLifetimeScope:**
    -   En la escena actual, crea un objeto vacío llamado `GameContext`.
    -   Añade el componente `GameLifetimeScope` (una vez que VContainer esté instalado).
    -   Este objeto deberá ser persistente entre escenas. Crea un script `DontDestroyOnLoadManager` y añádelo al objeto.

### **Iteración 2: Núcleo Determinista (C# Puro)**

**Objetivo:** Implementar las estructuras de datos fundamentales y la lógica del motor de combate sin tocar Unity.

1.  **Entidades Básicas (en `AetherDuel.Core`):**
    -   `Stats.cs`: Una `struct` o `class` inmutable con las estadísticas: STR, DEX, TEC, SUP, CON, FOC.
    -   `Unit.cs`: Una clase que represente una unidad de combate. Debe tener: `Id` (int), `Name` (string), `BaseStats` (Stats), `CurrentHP` (int), `CurrentMP` (int), `ActionGauge` (float para el sistema CTB).
2.  **Interfaces de Comando (en `AetherDuel.Core`):**
    -   `ICombatCommand.cs`: Define la interfaz para los comandos con los métodos `void Execute(CombatState state)` y `void Undo()`.
3.  **Estado del Combate (en `AetherDuel.Core`):**
    -   `CombatState.cs`: Una clase que mantenga el estado actual de la batalla. Debe contener: una lista de `Unit`, un identificador del turno actual, un log de comandos ejecutados y el RNG determinista.
4.  **Generador de Números Aleatorios (RNG) (en `AetherDuel.Core`):**
    -   `DeterministicRNG.cs`: Implementa una clase que envuelva `System.Random`. Debe ser inicializada con una semilla en el constructor.

### **Iteración 3: Lógica del Motor de Combate (C# Puro)**

**Objetivo:** Crear la lógica que procesa los turnos y calcula el daño.

1.  **Fórmula de Daño (en `AetherDuel.Core`):**
    -   Crea una clase estática `DamageFormulas.cs` que implemente el método `CalculateDamage(int baseDamage, int defense)`. Utiliza la fórmula:
    $$DañoReal = DañoBase \times \left( \frac{100}{100 + Defensa} \right)$$
2.  **Comando de Ataque (en `AetherDuel.Core`):**
    -   Implementa la clase `AttackCommand : ICombatCommand`.
    -   El comando debe recibir el ID del atacante, el ID del objetivo y una referencia al `DamageFormulas`.
    -   En el método `Execute(CombatState state)`, debe:
        -   Obtener las unidades por ID.
        -   Calcular el daño usando `DamageFormulas`.
        -   Restar el daño al HP del objetivo y registrar el evento en el log del `CombatState`.
3.  **Motor de Combate Base (en `AetherDuel.Core`):**
    -   `CombatEngine.cs`: Crea la clase principal que orquestará la batalla. Debe tener métodos para:
        -   Inicializar una batalla con una semilla y las unidades participantes.
        -   Ejecutar un comando recibido.
        -   Calcular el siguiente turno usando la estadística DEX y el sistema de `ActionGauge` (CTB).

---

**Instrucciones para la IA:** Comienza por la **Iteración 1**. Genera el código y los pasos necesarios para completar las tareas de configuración. Una vez verificado que el proyecto en Unity tiene la estructura y los `.asmdef` correctos, procederemos a la **Iteración 2**.