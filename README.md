# BestPracticesWorkshop
# Core MVC - Best Practices Workshop 🚀

Este repositorio contiene la resolución del taller práctico de arquitectura y refactorización sobre un sistema Core MVC, aplicando patrones de diseño orientados a objetos y principios de ingeniería de software corporativa (SOLID).

## 🛠️ Tecnologías e Infraestructura
* **Entorno de Simulación:** HTML5 / JavaScript Avanzado (POO) homologado a lógica C# (.NET Core).
* **Diseño UI/UX:** Tailwind CSS & Phosphor Icons.
* **Paradigma:** Programación Orientada a Objetos (POO).

## 📊 Arquitectura del Sistema
El proyecto ha sido desacoplado de un monolito rígido hacia una arquitectura limpia y distribuida en capas lógicas:

1. **Capa Core (Entidades):** Clases puras de negocio que encapsulan las propiedades nativas y los metadatos inyectados.
2. **Capa Factory (`Factory Method`):** Centraliza el flujo creacional de nuevos componentes evitando el uso destructivo de la palabra clave `new` en el código cliente.
3. **Capa de Persistencia (`Repository`):** Aísla la base de datos mediante contratos de interfaz estricta, implementando almacenamiento volátil en memoria para pruebas de aseguramiento de calidad (QA).

## 💎 Slogan del Proyecto
> "Calidad certificada, tu puerta al éxito"

## 👤 Autor
* **Wilson Egas** - Estudiante de Ingeniería de Software e IT.
