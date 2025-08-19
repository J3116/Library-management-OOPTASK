# 📘 Library Management – C# OOP Task

This project is a **simple Object-Oriented Programming (OOP)** exercise in **C#**, showcasing the use of:

- **Classes** (`Book`, `Member`, `StudentMember`, `TeacherMember`)
- **Constructors** (to initialize objects with data)
- **Abstract Classes & Methods** (`Member` base class, `CalculateLateFee` overridden in subclasses)
- **Interfaces** (`IBorrowable` for borrowing/returning behavior)
- **Encapsulation** (private fields with getters/setters)
- **Polymorphism** (different late fee calculation for `StudentMember` vs `TeacherMember`)

---

## 🚀 Features
- Create **Books** with title and author.  
- Add different **Members** (Student or Teacher).  
- Borrow and return books through the **IBorrowable interface**.  
- Simulate **late returns** with penalties:
  - Students → `daysLate * 0.5`
  - Teachers → `daysLate * 0.2`  
- Print all actions to the console.

---

## 🛠️ Example Output
```text
== Books ==
C# Basics by John Doe
OOP in Depth by Jane Smith

== Members ==
memberId=101
Name is: Ahmed
memberId=201
Name is: Sara

== Borrowing ==
Student Ahmed borrowed C# Basics
C# Basics is already borrowed.
Teacher Sara borrowed OOP in Depth

== Returning Late & Calculating Fees ==
Student Ahmed returned C# Basics
Late fee for Student (4 days): 2
Teacher Sara returned OOP in Depth
Late fee for Teacher (5 days): 1


🎯 Learning Objectives

This project demonstrates how OOP concepts can be applied in practice:

Define classes with constructors.

Use interfaces for shared behavior.

Apply abstract classes for base functionality.

Practice inheritance and polymorphism.
