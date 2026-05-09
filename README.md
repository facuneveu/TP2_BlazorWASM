# TP N°2 — Programación III / Aplicación Móvil
## Blazor WebAssembly Stand-Alone (.NET 9.0)

---

## 📋 Descripción

Trabajo Práctico N°2 desarrollado con **Blazor WebAssembly** (.NET 9.0) que implementa:

- Modelado de datos con la clase `Persona`
- Componentes Razor reutilizables con parámetros
- Página de lista con datos ficticios y estilos Bootstrap
- Control de acceso (Login) con validación de credenciales

---

## 🗂️ Estructura del Proyecto

```
TP2_BlazorWASM/
├── Models/
│   └── Persona.cs              ← Modelo de datos (Punto 1)
├── Pages/
│   ├── Home.razor              ← Página principal con 4x componente Saludo
│   ├── ListaPersona.razor      ← Tabla de personas (/lista-personas) (Punto 1)
│   └── Login.razor             ← Control de acceso (/login) (Punto 3)
├── Components/
│   ├── App.razor
│   ├── Saludo.razor            ← Componente reutilizable con [Parameter] (Punto 2)
│   └── Layout/
│       ├── MainLayout.razor
│       └── NavMenu.razor       ← Menú con enlaces a todas las páginas
├── wwwroot/
│   ├── index.html
│   ├── css/app.css
│   └── images/
│       └── persona-generica.svg   ← Imagen genérica compartida
├── _Imports.razor
├── Program.cs
├── TP2_BlazorWASM.csproj
├── .gitignore
└── README.md
```

---

## 🚀 Cómo ejecutar

### Requisitos previos
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Pasos

```bash
# Clonar el repositorio
git clone <URL_DEL_REPOSITORIO>
cd TP2_BlazorWASM

# Restaurar dependencias
dotnet restore

# Ejecutar en modo desarrollo
dotnet run
```

Luego abrir el navegador en: `https://localhost:5001` o `http://localhost:5000`

---

## 🔑 Credenciales de acceso (Login)

| Campo      | Valor    |
|------------|----------|
| Usuario    | `alumno` |
| Contraseña | `1234`   |

---

## 🧩 Puntos implementados

| Punto | Descripción | Estado |
|-------|-------------|--------|
| 1.1   | Clase `Persona` en `Models/` | ✅ |
| 1.2   | `ListaPersona.razor` con 10 instancias y tabla Bootstrap | ✅ |
| 2.1   | `Saludo.razor` con `[Parameter] Nombre` | ✅ |
| 2.2   | 4 instancias de `Saludo` en `Home.razor` | ✅ |
| 3.1   | Página `Login.razor` con campos Usuario/Contraseña | ✅ |
| 3.2   | Validación: usuario `alumno` / contraseña `1234` | ✅ |
| Obs.1 | Estilos Bootstrap 5 en toda la UI | ✅ |
| Obs.2 | Links en NavMenu para todas las páginas | ✅ |
| Obs.3 | `.gitignore` configurado (excluye DLLs, bin/, obj/) | ✅ |

---

## 📚 Tecnologías utilizadas

- **Blazor WebAssembly** (.NET 9.0)
- **Bootstrap 5.3**
- **Bootstrap Icons 1.11**
- **C#**

---

*ITES — Santa Rosa, La Pampa*
