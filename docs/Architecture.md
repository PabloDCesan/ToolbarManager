# Arquitectura

## Proyectos

- ToolbarManager.App
  - Interfaz gráfica (WPF)

- ToolbarManager.Core
  - Modelos
  - Interfaces
  - Enums

- ToolbarManager.Infrastructure
  - Persistencia
  - Acceso al sistema operativo
  - Manejo de iconos

## Principios

- La UI no conoce cómo se guarda la configuración.
- Core no depende de WPF.
- Infrastructure implementa los contratos definidos en Core.