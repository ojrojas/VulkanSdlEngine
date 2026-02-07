# Vulkan + SDL3 Engine in .NET 10

Este proyecto es un motor gráfico básico utilizando .NET 10, Vulkan y SDL3 sin bindings de terceros. Utiliza `[LibraryImport]` para interoperabilidad directa con las librerías nativas.

## Requisitos

Para ejecutar este proyecto en Linux, necesitas instalar las librerías de desarrollo de SDL3 y Vulkan.

### 1. Instalar SDL3
Actualmente, SDL3 puede requerir ser compilado desde la fuente o instalado desde repositorios experimentales/recientes, ya que es una versión nueva.

```bash
# Ejemplo para Ubuntu (si está disponible) o compilar desde: https://github.com/libsdl-org/SDL
sudo apt-get install libsdl3-dev
```

### 2. Instalar Vulkan
```bash
sudo apt-get install libvulkan-dev vulkan-tools
```

## Estructura del Proyecto

- `SDL3.cs`: Definiciones P/Invoke para SDL3.
- `Vulkan.cs`: Definiciones P/Invoke para Vulkan (subconjunto básico).
- `Program.cs`: Lógica de inicialización:
  1. Inicializa SDL3 Video.
  2. Crea una ventana compatible con Vulkan.
  3. Obtiene las extensiones requeridas por SDL para Vulkan.
  4. Crea la `VkInstance` de Vulkan.

## Ejecución

```bash
dotnet run
```

## Notas sobre Bindings
Este proyecto utiliza `unsafe` blocks para manejar punteros de Vulkan y estructuras complejas de forma eficiente, siguiendo el estándar de .NET para interoperabilidad de alto rendimiento.
