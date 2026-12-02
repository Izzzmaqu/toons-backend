# Modelo de datos

Propuesta de Persona 3, revisada por Persona 2. Se puede modificar: ver el README para saber cómo.
Son 12 tablas en PostgreSQL con nombres en `snake_case` (paquete `EFCore.NamingConventions`).

```mermaid
erDiagram
    roles ||--o{ usuarios : tiene
    usuarios ||--o{ obras : crea
    idiomas ||--o{ obras : usa
    obras ||--o{ obras_etiquetas : tiene
    etiquetas ||--o{ obras_etiquetas : clasifica
    obras ||--o{ capitulos : contiene
    capitulos ||--o{ paginas : contiene
    usuarios ||--o{ favoritos : marca
    obras ||--o{ favoritos : recibe
    usuarios ||--o{ lecturas : realiza
    capitulos ||--o{ lecturas : recibe
    usuarios ||--o{ comentarios : escribe
    obras ||--o{ comentarios : recibe
    comentarios ||--o{ comentarios : responde
    usuarios ||--o{ calificaciones : otorga
    obras ||--o{ calificaciones : recibe

    roles {
        int id PK
        string nombre UK
        string descripcion
        bool puede_publicar
        bool puede_moderar
        bool puede_administrar
    }
    usuarios {
        int id PK
        string nombre
        string correo UK
        string contrasena_hash
        int rol_id FK
        int intentos_fallidos
        datetime bloqueado_hasta
        datetime fecha_registro
        string avatar_url
        bool activo
        datetime ultimo_acceso
    }
    idiomas {
        int id PK
        string nombre UK
        string codigo UK
        bool activo
    }
    obras {
        int id PK
        string titulo
        string descripcion
        string portada
        int creador_id FK
        int idioma_id FK
        datetime fecha_creacion
        string tipo
        string estado
        string clasificacion_edad
        datetime fecha_actualizacion
    }
    etiquetas {
        int id PK
        string nombre UK
        string descripcion
    }
    obras_etiquetas {
        int obra_id PK
        int etiqueta_id PK
    }
    capitulos {
        int id PK
        int obra_id FK
        int numero
        string titulo
        datetime fecha_publicacion
    }
    paginas {
        int id PK
        int capitulo_id FK
        int numero
        string url_imagen
    }
    favoritos {
        int usuario_id PK
        int obra_id PK
        datetime fecha_marcado
    }
    lecturas {
        int id PK
        int usuario_id FK
        int capitulo_id FK
        datetime fecha_lectura
        int ultima_pagina
        bool completado
    }
    comentarios {
        int id PK
        int usuario_id FK
        int obra_id FK
        int comentario_padre_id FK
        string texto
        bool visible
        datetime fecha
    }
    calificaciones {
        int id PK
        int usuario_id FK
        int obra_id FK
        int puntaje
        datetime fecha
    }
```

## Restricciones

| Tabla | Restricción |
|---|---|
| roles, idiomas, etiquetas | `nombre` único |
| usuarios | `correo` único |
| idiomas | `codigo` único (puede ser nulo, y varios idiomas pueden no tener código) |
| obras | `tipo` en (`manga`, `manhwa`, `manhua`, `webtoon`, `comic`), `estado` en (`en_emision`, `finalizada`, `pausada`, `cancelada`) y `clasificacion_edad` en (`todo_publico`, `+13`, `+16`, `+18`) (CHECK) |
| lecturas | `ultima_pagina` mayor o igual que 1 (CHECK) |
| comentarios | `comentario_padre_id` es nulo o apunta a otro comentario (clave foránea a sí misma) |
| capitulos | único (`obra_id`, `numero`) |
| paginas | único (`capitulo_id`, `numero`) |
| calificaciones | único (`usuario_id`, `obra_id`) y `puntaje` entre 1 y 5 (CHECK) |
| obras_etiquetas | clave primaria compuesta (`obra_id`, `etiqueta_id`) |
| favoritos | clave primaria compuesta (`usuario_id`, `obra_id`) |

## Comportamiento al borrar

- **Cascade** (se borra lo dependiente): filas de `obras_etiquetas` y `favoritos` (tablas puente), `paginas` de un capítulo y `capitulos` de una obra.
- **Restrict** (la base impide borrar si hay dependientes): todas las demás claves foráneas, por ejemplo un usuario con obras, un rol con usuarios, un idioma con obras, un capítulo con lecturas, una obra con comentarios y calificaciones o un comentario con respuestas.

## Columnas agregadas por `ExtensionesDeDiseno`

Todas tienen valor por defecto o aceptan nulo, así que las filas existentes siguen siendo válidas.

| Tabla | Columna | Valor por defecto |
|---|---|---|
| roles | `descripcion` | nulo |
| roles | `puede_publicar`, `puede_moderar`, `puede_administrar` | `false` |
| usuarios | `avatar_url`, `ultimo_acceso` | nulo |
| usuarios | `activo` | `true` |
| idiomas | `codigo` | nulo |
| idiomas | `activo` | `true` |
| obras | `tipo` | `webtoon` |
| obras | `estado` | `en_emision` |
| obras | `clasificacion_edad` | `todo_publico` |
| obras | `fecha_actualizacion` | momento de la inserción |
| lecturas | `ultima_pagina` | `1` |
| lecturas | `completado` | `false` |
| comentarios | `comentario_padre_id` | nulo |
| comentarios | `visible` | `true` |
| etiquetas | `descripcion` | nulo |

## Triggers

Tres triggers `BEFORE UPDATE` mantienen las fechas sin intervención del código: `trg_obras_actualizacion` actualiza `obras.fecha_actualizacion`, `trg_lecturas_fecha` actualiza `lecturas.fecha_lectura` y `trg_calificaciones_fecha` actualiza `calificaciones.fecha`. Se crean en la misma migración y el `Down` los elimina.

## Datos de ejemplo

En Development, `SembradorDatos` llena una base vacía con datos ficticios y deterministas (semilla fija): 2 roles, 5 usuarios, 3 idiomas, 8 etiquetas, 10 obras (`portada-01.svg` a `portada-10.svg`), 40 capítulos, de 3 a 5 páginas por capítulo, 300 lecturas repartidas en los últimos 6 meses, favoritos, comentarios y calificaciones. Las fechas son relativas al momento de sembrar, así los reportes por mes siempre tienen datos recientes.
