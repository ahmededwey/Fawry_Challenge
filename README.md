#  Quantum Car Factory

##  Overview

This project is a simple simulation of a **Car Factory system** built using **C# and OOP principles**.

The system allows creating cars with different engine types and controlling their behavior such as starting, stopping, accelerating, and braking.

---

##  Features

* Create cars with different engine types:

  * Gasoline Engine
  * Electronic Engine
  * Hybrid Engine (Gas + Electric)
* Replace engine at runtime
* Control car speed:

  * Start
  * Stop
  * Accelerate
  * Brake
* Hybrid engine switches automatically:

  * Uses an electric engine below 50 km/h
  * Uses a gas engine at 50 km/h and above

---

##  Project Structure

```
QuantumCar/
│
├── Program.cs
├── Models/
│   └── Car.cs
│
├── Engines/
│   ├── Interfaces/
│   │   └── IEngine.cs
│   │
│   ├── Gasoline/
│   │   └── GasolineEngine.cs
│   │
│   ├── Electric/
│   │   └── ElectronicEngine.cs
│   │
│   └── Hybrid/
│       └── MixedHybridEngine.cs
│
├── Factory/
│   └── CarFactory.cs
│
└── Common/
    └── Enums.cs
```

---

## 🧠 OOP Concepts Used

* **Encapsulation** → Car controls its own state
* **Abstraction** → Using `IEngine` interface
* **Polymorphism** → Different engine behaviors
* **Composition** → Car has an Engine

---

## 🧩 SOLID Principles Applied

* **S - Single Responsibility**
  Each class has one responsibility (Car, Engine, Factory)

* **O - Open/Closed**
  New engine types can be added without modifying existing code

* **L - Liskov Substitution**
  Any engine can replace another

* **I - Interface Segregation**
  Simple interface for engine behavior

* **D - Dependency Inversion**
  Car depends on abstraction (`IEngine`) not concrete classes

---

##  How to Run

1. Open the project in Visual Studio
2. Build the solution
3. Run `Program.cs`

---

##  Example Usage

* Create a hybrid car
* Start the car
* Accelerate multiple times
* Observe engine switching behavior
* Replace engine and test again

---

##  Notes

* This project focuses on **design**, not real engine logic
* Internal engine implementation is simplified
* Code is written at a **junior level with clean structure**

---

##  Future Improvements

* Add logging system
* Use Dependency Injection
* Add unit testing
* Improve hybrid engine logic

---

##  Author

Ahmed Mahmoud Mohamed Adawi (Junior .NET Developer)
