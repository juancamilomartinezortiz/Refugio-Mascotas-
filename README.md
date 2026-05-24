# 🐾 Sistema de Refugio de Mascotas

Sistema web para la gestión de mascotas abandonadas, reportes de maltrato y procesos de adopción.

## 👥 Integrantes del Equipo

- Juan Camilo Martinez Ortiz
- Eymer Daniel Villamarin Flor
- Aleks Steban Imbachi Granda

## 🛠️ Tecnologías Utilizadas

### Backend
- **.NET 10** (C#)
- **Minimal APIs**
- **Dapper** (acceso a datos)
- **SQLite** (base de datos)
- **Scalar/OpenAPI** (documentación)
- **Clean Architecture** + **Patrón Repositorio**

### Frontend
- **Blazor WebAssembly**
- **Bootstrap 5** (diseño)

## 📋 Funcionalidades

El sistema cuenta con **5 módulos completos** con operaciones CRUD:

| Módulo | Descripción |
|---|---|
| 👤 **Usuarios** | Gestión de personas registradas en el sistema |
| 🐶 **Mascotas** | Registro de animales abandonados |
| 📋 **Reportes** | Reportes de maltrato y abandono |
| ✉️ **Solicitudes** | Solicitudes de adopción |
| 🏠 **Adopciones** | Registro final de adopciones completadas |

## 🚀 Cómo Ejecutar el Proyecto

### Prerrequisitos
- .NET 10 SDK instalado
- DBeaver (opcional, para ver la BD)

### Pasos

1. **Clonar el repositorio:**
git clone https://github.com/tuusuario/Refugio-Mascotas.git

2. **Ejecutar el Backend (API):**
cd Api
dotnet run

La API quedará corriendo en `http://localhost:5112`

3. **Ejecutar el Frontend (Blazor):**
   En otra terminal:
   cd Client
dotnet run

El frontend quedará corriendo en `http://localhost:5247`

4. **Abrir en el navegador:**
http://localhost:5247

## 📂 Estructura del Proyecto
API_Clinica_PreFinal/
├── Api/                    → Backend (API REST)
│   └── Endpoints/          → Definición de rutas
├── Core/                   → Lógica de negocio
│   ├── Modules/            → Módulos del sistema
│   │   ├── Usuarios/
│   │   ├── Mascotas/
│   │   ├── Reportes/
│   │   ├── Solicitudes/
│   │   └── Adopciones/
│   └── Shared/             → Código compartido
├── Client/                 → Frontend Blazor
│   ├── Pages/              → Páginas web
│   └── Services/           → Conexión con API
└── Data/                   → Base de datos SQLite
# 🎓 Contexto

Proyecto final de la asignatura de aplicaciones web
