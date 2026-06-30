# Architecture Decisions

## ADR-001
Fecha: 2026-06-30

### Decisión
Utilizar .NET 8 LTS.

### Motivo
Es la versión LTS actual, estable y con soporte de largo plazo.

---

## ADR-002

### Decisión
Utilizar WPF + XAML.

### Motivo
Permite una interfaz de escritorio nativa para Windows y ofrece un excelente soporte para ventanas flotantes, estilos y personalización.

---

## ADR-003

### Decisión
Separar la solución en tres proyectos.

### Motivo

ToolbarManager.App
Interfaz de usuario.

ToolbarManager.Core
Modelos, contratos y lógica independiente de la UI.

ToolbarManager.Infrastructure
Persistencia y acceso al sistema operativo.

---

## ADR-004

### Decisión
El proyecto apunta exclusivamente a Windows 10 y Windows 11.

### Motivo
El objetivo es aprovechar las APIs de Windows sin buscar portabilidad multiplataforma.

---

## ADR-005

### Decisión
El MVP tendrá una única toolbar.

### Motivo
Reducir el alcance para asegurar una primera versión completa y mantenible.

---

## ADR-006

### Decisión

No modificar la barra de tareas de Windows.

### Motivo

Toolbar Manager utilizará ventanas WPF independientes, sin bordes, posicionadas sobre el Working Area del escritorio.

Esto evita depender de implementaciones internas de Explorer y mejora la compatibilidad con futuras versiones de Windows.

---

## ADR-007

### Menú contextual del área de notificación

El menú contextual será minimalista y contendrá únicamente las acciones de uso frecuente.

Estructura:

- Mostrar Toolbar / Ocultar Toolbar (incluido cambio dinámico según el estado)
- Auto Hide (opción con check)
- Separador
- Configuración...
- Separador
- Salir

Decisiones:

- El icono del área de notificación mostrará "Toolbar Manager" al pasar el cursor.
- El menú no tendrá un título propio.
- "Iniciar con Windows" formará parte de la ventana de Configuración y no del menú contextual.
- Solo podrá existir una única ventana de Configuración al mismo tiempo.
- Click izquierdo: sin acción.
- Click derecho: abre el menú contextual.
- Doble click izquierdo: abre la ventana de Configuración.