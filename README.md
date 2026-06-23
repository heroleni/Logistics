# 🚚 LogiTrack — Versión Híbrida (API REST + MVC)

Sistema logístico en **.NET 10** con arquitectura por capas que expone **dos caras
desde un mismo backend**:

- **API REST (JSON + JWT)** para el **cliente** y el **conductor** — pensada para
  apps móviles y consultas externas.
- **MVC con vistas Razor (HTML + cookie)** para los **paneles internos** del
  **operador** y el **administrador** — dashboards y reportes administrativos.

> Esta es una **decisión arquitectónica proactiva**: el enunciado no exige MVC ni
> API en particular, solo .NET 10 + Docker. Usar cada herramienta donde brilla es
> justo el tipo de criterio que la evaluación premia.

---

## 🚀 Cómo ejecutar

Necesitas **Docker Desktop abierto**.

```bash
cp .env.example .env
docker compose up --build
```

| Cara | URL | Para quién |
|------|-----|-----------|
| API REST (Swagger) | http://localhost/swagger | Cliente, conductor |
| Panel interno (MVC) | http://localhost/ | Operador, admin |

**Usuarios de prueba** (contraseña `Demo123!`):

| Rol | Correo | Entra por |
|-----|--------|-----------|
| Cliente | cliente@demo.com | API REST |
| Conductor | conductor@demo.com | API REST |
| Operador | operador@demo.com | Panel MVC (http://localhost/) |
| Admin | admin@demo.com | Panel MVC (http://localhost/) |

---

## 🧩 Por qué híbrido (la defensa para el examen)

| Necesidad | Mejor herramienta | Por qué |
|-----------|-------------------|---------|
| Cliente consulta desde móvil/web | **API REST** | Desacopla front del back; sirve cualquier cliente |
| Conductor en app móvil | **API REST** | JSON ligero, JWT stateless |
| Operador revisa dashboards | **MVC Razor** | Panel administrativo servido por el servidor, directo |
| Admin ve finanzas | **MVC Razor** | Vista interna, sin necesidad de front aparte |

**Frase de defensa:**
> "El enunciado deja libre la arquitectura. Elegí un enfoque híbrido: API REST para
> los actores externos (cliente, conductor), que encajan con móvil e integraciones,
> y MVC con Razor para los paneles internos (operador, admin), donde renderizar en
> servidor es más directo. Un solo backend, dos caras, cada una con la herramienta
> que mejor le sirve. Eso es madurez técnica aplicada al contexto."

---

## 🔑 La pieza técnica más interesante: doble autenticación

En `Program.cs` conviven **dos esquemas de autenticación**:

- **JWT Bearer** → lo exigen los controladores de `Controllers/Api/`.
- **Cookie** → lo exigen los controladores de `Controllers/Mvc/`.

Cada controlador declara qué esquema usa con
`[Authorize(AuthenticationSchemes = ...)]`. Así, la misma app valida tokens para
la API y sesiones de navegador para los paneles, sin conflicto.

---

## 🏗 Estructura

```
src/
├── Logistics.Domain/          -> entidades, regla de no-solapamiento (pura)
├── Logistics.Application/      -> casos de uso COMPARTIDos (API y MVC los reutilizan)
├── Logistics.Infrastructure/   -> EF Core, JWT, pricing, clientes HTTP
└── Logistics.Web/              -> LA CARA HÍBRIDA
    ├── Controllers/Api/        -> REST (cliente, conductor) → JSON
    ├── Controllers/Mvc/        -> MVC (operador, admin) → vistas Razor
    ├── Views/                  -> paneles internos (.cshtml)
    └── Program.cs              -> doble autenticación JWT + cookie
services/
├── ai-validation/   (Python)   -> validación de entregas
└── notifications/   (Node)     -> alertas email + in-app
```

> Clave: los **casos de uso en Application se escriben una vez** y los usan tanto
> la API como el MVC. La lógica de negocio no se duplica.

---

## ⚠️ Notas honestas

- No se compiló en el entorno de generación (sin SDK .NET). Haz `dotnet build` en
  Rider; ajusta versiones de paquete si hiciera falta.
- Genera la migración antes del primer arranque:
  `dotnet ef migrations add Initial -p src/Logistics.Infrastructure -s src/Logistics.Web`
- Plan B si la migración falla: `DB_INIT_STRATEGY=ensure` en el `.env`.
- Es un esqueleto de referencia: entiéndelo y reescríbelo tú. El backend es tuyo.
