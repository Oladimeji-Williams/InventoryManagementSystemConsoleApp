# Inventory Management System Project Plan

## Project Summary
This document outlines the project plan, system requirements, and design for the Inventory Management System. The application is a console-based C# program that allows users to manage product records in memory during a single session.

## Project Plan

### Phase 1: Project Setup

- Create the .NET console application
- Define the main menu structure
- Set up the main program loop

### Phase 2: Product Creation

- Prompt the user for product name, price, and quantity
- Validate the entered values
- Store valid product data in memory

### Phase 3: Inventory Viewing

- Display all saved products
- Show product number, name, price, and quantity
- Show a message when inventory is empty

### Phase 4: Product Update

- Create an update submenu
- Allow product name updates
- Allow product price updates
- Allow product quantity updates
- Validate selected product index and new input values

### Phase 5: Product Removal

- Let the user select a product by number
- Validate the selection
- Remove the selected product from inventory

### Phase 6: Validation and User Experience

- Reject empty product names
- Reject negative prices
- Reject negative quantities
- Reject invalid menu choices
- Prevent update or removal when inventory is empty

### Phase 7: Improvement and Refactoring

- Replace parallel lists with a `Product` class
- Add persistent storage
- Add testing
- Improve maintainability and scalability

## Functional Requirements

- The system shall allow the user to add a product
- The system shall allow the user to enter a product name
- The system shall allow the user to enter a product price
- The system shall allow the user to enter a product quantity
- The system shall display all products in inventory
- The system shall allow the user to update a product name
- The system shall allow the user to update a product price
- The system shall allow the user to update a product quantity
- The system shall allow the user to remove a product
- The system shall allow the user to exit the application
- The system shall notify the user when inventory is empty
- The system shall notify the user when invalid input is entered

## Non-Functional Requirements

- The application should provide clear and simple console prompts
- The application should validate user input before saving or updating data
- The application should respond quickly to menu actions
- The application should be easy to maintain and extend
- The application should use readable and organized method-based logic
- The application should prevent crashes caused by invalid menu input
- The application should be understandable for beginner-level C# developers

## Project Design

### Design Approach
The system uses a menu-driven console interface. The user interacts with the program by selecting numbered options from the main menu and update submenu.

### Data Design
The current implementation stores inventory data in three parallel lists:

- `ProductNames`
- `ProductPrices`
- `ProductQuantities`

Each product is represented by matching indexes across the three lists.

### Main Components

- `Main()`
  Runs the application loop and handles the main menu
- `AddProduct()`
  Collects product details and validates input before saving
- `UpdateProduct()`
  Displays the update submenu and routes update actions
- `UpdateProductName()`
  Updates the selected product name
- `UpdateProductPrice()`
  Updates the selected product price
- `UpdateProductQuantity()`
  Updates the selected product quantity
- `ViewProducts()`
  Displays all stored products
- `RemoveProduct()`
  Removes a selected product from the lists
- `HasProduct()`
  Checks whether the inventory contains at least one product
- `TryGetProductIndex()`
  Validates the selected product number before update or deletion

### Input Validation Rules

- Product name must not be empty
- Product price must be a valid number
- Product price must not be negative
- Product quantity must be a valid integer
- Product quantity must not be negative
- Product number must be within the available inventory range

### Design Strengths

- Simple structure for a beginner-level project
- Clear separation of features into individual methods
- Reusable validation logic for product selection
- Easy to test manually through the console

### Design Limitations

- Data is not saved after the program closes
- Parallel lists are harder to maintain than a `Product` object
- The application does not yet support search, sorting, or reports

## Flowchart

```mermaid
flowchart TD
    A([Start]) --> B[Initialize product lists]
    B --> C[Set running = true]
    C --> D{running?}

    D -->|Yes| E[Display main menu]
    E --> F{Select option}

    F -->|Add Product| G[Enter name, price, and quantity]
    G --> H{Input valid?}
    H -->|Yes| I[Save product]
    H -->|No| J[Show input error]
    I --> D
    J --> D

    F -->|Update Product| K{Inventory has product?}
    K -->|No| L[Show no product message]
    K -->|Yes| M[Display update menu]
    L --> D

    M --> N{Select update option}
    N -->|Update Name| O[Choose product and enter new name]
    N -->|Update Price| P[Choose product and enter new price]
    N -->|Update Quantity| Q[Choose product and enter new quantity]
    N -->|Back| D
    N -->|Invalid| R[Show invalid choice]
    R --> M

    O --> S{Selection and input valid?}
    P --> S
    Q --> S
    S -->|Yes| T[Apply update]
    S -->|No| U[Show validation error]
    T --> M
    U --> M

    F -->|View Inventory| V{Inventory has product?}
    V -->|Yes| W[Display all products]
    V -->|No| L
    W --> D

    F -->|Remove Product| X{Inventory has product?}
    X -->|No| L
    X -->|Yes| Y[Choose product to remove]
    Y --> Z{Valid product number?}
    Z -->|Yes| AA[Remove product]
    Z -->|No| AB[Show invalid product number]
    AA --> D
    AB --> D

    F -->|Exit| AC[Set running = false]
    F -->|Invalid| AD[Show invalid menu choice]
    AD --> D

    AC --> AE([End])
```

## Suggested Future Design Upgrade

- Create a `Product` class with `Name`, `Price`, and `Quantity` properties
- Replace parallel lists with `List<Product>`
- Separate inventory operations into a service class
- Add file or database persistence
- Add unit tests for product validation and update logic
