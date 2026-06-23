# 👋 EMPIEZA AQUÍ — versión Híbrida

## La idea en una frase
Un backend .NET 10, dos caras: API REST (cliente/conductor) + MVC Razor (operador/admin).

## Ejecutar
1. Docker Desktop abierto.
2. cp .env.example .env
3. docker compose up --build
4. API:  http://localhost/swagger   |   Panel:  http://localhost/

## Orden de lectura del código
1. Program.cs -> mira la DOBLE autenticación (JWT + cookie). Es lo más característico.
2. Controllers/Api/ShipmentsApiController.cs -> devuelve JSON (return Ok).
3. Controllers/Mvc/DashboardController.cs -> devuelve vistas (return View).
4. Application/Shipments/ShipmentHandlers.cs -> casos de uso que AMBAS caras reutilizan.
5. Domain/Services/DriverSchedulingService.cs -> la regla de no-solapamiento.

## Defensa de una línea
"API REST para actores externos, MVC para paneles internos, un solo backend.
Cada herramienta donde brilla."
