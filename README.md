# Practica Pilas y Colas Aplicadas a Problemas Reales

**Materia:** Estructura de Datos
**Alumno:** José Rafael Castillo
**Matricula:** 2024-1549
**Fecha:** 2026-04-01

## Objetivo

Aplicar e implementar las estructuras de datos Pila y Cola en la resolución de problemas reales, fortaleciendo la comprensión de sus operaciones básicas (push, pop, enqueue, dequeue) y su utilidad en situaciones del mundo real.

## Contenido del Proyecto

### Parte I - Pilas (Stacks)

**Ejercicio: Navegación en un Navegador Web**

Implementación de un navegador web simulado que gestiona el historial de navegación mediante una estructura de pila.

**Requerimientos cumplidos:**
- ✅ Pila para guardar historial de navegación
- ✅ Función para visitar nuevas páginas
- ✅ Retroceder a página anterior
- ✅ Avanzar a página siguiente (después de retroceder)
- ✅ Mostra historial completo con indicador visual

**Características:**
- Validación de URLs (no permite duplicados)
- Historial preservado al navegar hacia atrás
- Interfaz colorida en cyan
- Sistema de validaciones blindadas

### Parte II - Colas (Queues)

**Ejercicio: Sistema de Atención Bancaria**

Implementación de un sistema de atención a clientes que respeta el orden de llegada mediante una cola.

**Requerimientos cumplidos:**
- ✅ Cola con operaciones FIFO (First In First Out)
- ✅ Registrar nuevos clientes con tickets numerados
- ✅ Listar clientes en espera en orden de llegada
- ✅ Atender al siguiente cliente en la cola
- ✅ Mostrar próximo cliente a atender

**Características:**
- Sistema de tickets automáticos
- Respeto estricto del orden FIFO
- Interfaz colorida en magenta
- Mensajes de confirmación para cada operación

## Estructura del Proyecto

```
PracticasPI-Colas-y-Pilas/
├── Models/                 # Clases de datos puros
│   ├── PaginaWeb.cs       # Modelo para páginas web
│   └── Cliente.cs         # Modelo para clientes bancarios
├── Estructuras/            # Lógica de pilas y colas
│   ├── NavigadorWeb.cs    # Implementación de pila
│   └── ColaBanco.cs       # Implementación de cola
├── Menus/                  # Interacción con usuario
│   ├── MenuPrincipal.cs   # Menú de selección
│   ├── MenuNavegador.cs   # Menú del navegador
│   └── MenuBanco.cs       # Menú del banco
├── Consola/                # Utilidades visuales
│   └── UtilidadesConsola.cs # Colores y formatos
├── Validaciones/           # Validación de entradas
│   └── ValidadorEntrada.cs # Validadores blindados
└── Program.cs              # Punto de entrada

```

## Principios Implementados

- **SOLID:** Separación estricta de responsabilidades
- **DRY:** No repetir código, reutilizar componentes
- **Inyección de Dependencias:** Paso de instancias en constructores
- **Validaciones blindadas:** TryParse y Regex para evitar excepciones
- **Comentarios precisos:** Explicación del "por qué" no del "qué"

## Cómo Executar

### Requisitos
- .NET 9.0 o superior
- Visual Studio Code o Visual Studio

### Pasos

1. Clona el repositorio:
```bash
git clone https://github.com/Raffyxone/PracticasPI-Colas-y-Pilas.git
cd PracticasPI-Colas-y-Pilas
```

2. Restaura dependencias:
```bash
dotnet restore
```

3. Ejecuta la aplicación:
```bash
dotnet run
```

4. Sigue el menú interactivo:
   - Opción 1: Ir al Navegador Web (Pila)
   - Opción 2: Ir al Sistema Bancario (Cola)
   - Opción 3: Salir

## Casos de Prueba

### Navegador Web
1. Navega a 3 páginas diferentes
2. Retrocede y verifica que el historial se mantiene
3. Avanza nuevamente
4. Ver historial completo

### Sistema Bancario
1. Registra 3 clientes
2. Verifica que estén en orden FIFO
3. Atiende clientes y observa cómo se actualiza la cola
4. Registra un nuevo cliente mientras otros están siendo atendidos

## Análisis de Complejidad

| Estructura | Operación | Complejidad |
|-----------|-----------|-----------|
| Pila | Push | O(1) |
| Pila | Pop | O(1) |
| Pila | Peek | O(1) |
| Cola | Enqueue | O(1) |
| Cola | Dequeue | O(1) |
| Cola | Peek | O(1) |

## Conclusiones

- **Pila:** Ideal para historial, deshacer acciones y navegación
- **Cola:** Perfecta para sistemas de atención al público y tareas secuenciales
- La elección correcta de estructura es más importante que el rendimiento teórico

## Tecnologías Utilizadas

- C# .NET 9.0
- Console Application
- Expresiones Regulares (Regex)
- Genéricos (<T>)

## Autor

José Rafael Castillo
ITLA - Instituto Tecnológico de Las Américas

---

**Nota:** Este proyecto fue desarrollado como parte de la materia Estructura de Datos en el ITLA (2024-2026).
