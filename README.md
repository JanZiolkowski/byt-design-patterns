# BYT - Design Patterns
## Introduction
This repository was made as a part of the bachelor programme studies at the [Polish-Japanease Academy of Information Technology](https://pja.edu.pl/en/).
The specific course, for which the contents and functionality of the app are being evaluated is *Building and integration of the software systems* (BYT).

## Description of the Task:

**Load skeleton project “DesignPattern” to your IDE of choice and implement provided design patterns with following business context (already prepared).**
<ins>You need to only add code where there is explicit instruction for you to do so. Other classes are already prepared to properly function in a properly designed system.</ins>

### 1.	Factory Design Pattern (2 points)

This **creational pattern** defines an interface for creating an object but lets the subclasses decide which class to instantiate. The factory method lets a class defer instantiation to subclasses. 
It provides an interface for creating objects in a superclass but allows subclasses to alter the type of objects that will be created.
In our project, there are several database systems we want to support underneath a service called **DataAnalyticsEngine**.
To make things easy, we want to generalize and standardize the way we handle all of them, hence we need a factory to make the database creation and handling process generic. This will allow our analytics service to be written in a database-agnostic way.

### 2.	Adapter Design Pattern (3 points)

This is a **structural pattern** that allows objects with incompatible interfaces to work together. It acts as a bridge between two incompatible interfaces. 
This pattern is useful when you want to use existing classes, but their interfaces do not match the one you need. In our project, we have a simple HR system (a list of employees in a string array) that is supposed 
to be integrated with a third party billing system (**BillingSystem.cs**). 
All you need to do is implement an adapter class (**EmployeeAdapter**) so that it accepts a given format of data and makes it compatible with a third party 
billing system (at the end this system should be called in this adapter class with compatible data).

### 3.	Observer Design Pattern (5 points)

Defines a one-to-many dependency between objects so that when one object changes state, all its dependents are notified and updated automatically. Widely used for implementing distributed event-handling systems
where an object needs to notify other objects about its state changes without knowing who these objects are. In the Observer Design Pattern, an object (called a Subject) maintains a list of its dependents (called Observers).
It notifies them automatically whenever any state changes by calling one of their methods. 
The Other names of this pattern are Producer/Consumer and Publish/Subscribe.
In our project, a simple notification system is to be finished for a mobile phone retailer.
You need to implement an **Observer** class (entity that needs to be notified on a certain trigger) so that it works with the **Subject** class (message being passed). 
You need to analyze the information flow in the code and implement only necessary methods in **Observer** class.

## Useful links:
- [Refractoring Guru](https://refactoring.guru/design-patterns?classId=35a858ac-c7cd-4cf0-a1d1-eadc77572beb&assignmentId=04610f66-4f9c-4147-9579-e4d7c53b96a7&submissionId=5748d9c6-64f3-ed4f-42d9-db8445286a59)
- [Factory Design Pattern](https://refactoring.guru/design-patterns/factory-method)
- [Adapter Design Pattern](https://refactoring.guru/design-patterns/adapter)
- [Observer Design Pattern](https://refactoring.guru/design-patterns/observer)