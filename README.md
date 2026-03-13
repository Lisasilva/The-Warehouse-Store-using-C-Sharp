# The Warehouse Store - Database-Driven E-commerce Application

## Problem Statement

Modern e-commerce systems handle vast amounts of product, customer, and transaction data. Without a structured database and efficient backend, tracking inventory, managing orders, and ensuring data consistency becomes error-prone. **Warehouse Store** addresses these challenges by simulating a centralized warehouse system with a fully normalized relational database and integrated application interface.

## System Architecture

```
[Frontend - C# Forms] <---> [Backend - SQL Database (SQL Plus)]
       |                             |
       |--- Customer Interface        |--- Data Storage & Retrieval
       |--- Employee/Admin Interface  |
```

* **Frontend:** Windows Forms application (Visual Studio, C#)
* **Backend:** Relational database in SQL Plus
* **Integration:** Frontend communicates with backend to execute SQL queries in real time

## Database Design

* Normalized relational schema for **users, employees, product categories, carts, inventory, and orders**
* Entity-Relationship (ER) diagrams used to model relationships
* Ensures **data integrity, reduces redundancy**, and supports efficient queries for inventory and order processing

## Tech Stack

* **Frontend:** C# Windows Forms, Visual Studio
* **Backend Database:** SQL Plus (Oracle)
* **Data Modeling:** ER Diagrams, Schema Normalization
* **Version Control:** Git / GitHub

## Features

### Customer

* Register and log in
* Browse products across **Electronics, Clothing, Groceries, Accessories, Footwear**
* Add items to shopping cart and checkout
* View order history

### Admin / Employee

* Manage product inventory
* Update product availability
* Maintain customer and order records

## How to Run

1. Clone the repository:

```bash
git clone <repo-url>
```

2. Open `Warehouse.sln` in Visual Studio.
3. Ensure SQL Plus or compatible SQL database is installed and configured.
4. Update connection strings in the application to point to your database.
5. Build and run the solution.
6. Interact with the forms to simulate customer and admin workflows.
