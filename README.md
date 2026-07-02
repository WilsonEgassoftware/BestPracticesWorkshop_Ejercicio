# 🚀 BestPracticesWorkshop: Core MVC

> **Architectural Refactoring & SOLID Simulation:** Repositorio académico dedicado a la resolución del taller práctico de optimización arquitectónica sobre un sistema Core MVC. El proyecto ilustra la transición de un código monolítico acoplado hacia un ecosistema desacoplado mediante patrones de diseño GOF y diseño guiado por el dominio (DDD).

---

## 💎 Filosofía del Ecosistema
> "Calidad certificada, tu puerta al éxito."

---

## 🏗️ Topología Arquitectónica del Sistema

El núcleo de la aplicación ha sido meticulosamente segregado en capas lógicas independientes para garantizar la mantenibilidad y la testabilidad:

*   **📦 Capa Core (Domain Entities):** Modelos de negocio puros e inmutables que encapsulan las reglas e identidades nativas, además de soportar metadatos dinámicos inyectados.
*   **🏭 Capa Creacional (Factory Method Pattern):** Abstracción que centraliza el aprovisionamiento de instancias de vehículos, eliminando el acoplamiento rígido del operador `new` en los controladores de la aplicación.
*   **💾 Capa de Persistencia (Repository Pattern):** Implementación de contratos mediante interfaces estrictas (`IVehicleRepository`). Utiliza un almacén volátil *In-Memory* desacoplando por completo la interfaz de usuario de las dependencias físicas de base de datos.

---

## ⚡ Principios de Ingeniería Aplicados

*   **S.O.L.ID.:** Énfasis en el **Principio de Inversión de Dependencias (DIP)** mediante la inyección de abstracciones y el **Principio de Abierto/Cerrado (OCP)** al extender tipos de vehículos sin alterar el motor creacional.
*   **Clean Code:** Estructuras asíncronas, modularización de scripts y alta cohesión de componentes.

---

## 🛠️ Stack Tecnológico Homologado

| Componente | Framework / Herramienta | Rol Arquitectónico |
| :--- | :--- | :--- |
| **Simulación Core** | `JavaScript Avanzado (ES6+ / POO)` | Homologación funcional del comportamiento asíncrono y fuertemente tipado de **C# (.NET Core)**. |
| **Interfaz UI/UX** | `Tailwind CSS & Phosphor Icons` | Dashboard reactivo de monitoreo de hilos de ejecución en tiempo real con modo oscuro dinámico. |
| **Paradigma** | `Programación Orientada a Objetos` | Abstracción, Encapsulamiento, Polimorfismo y Herencia. |

---

## 👤 Autoría Corporativa

*   **Wilson Egas** 
    *   *Estudiante de Ingeniería de Software.*
    *   Universidad de las Américas (UDLA).

---
*Diseño e ingeniería de software con estándares de rendimiento empresarial.*
