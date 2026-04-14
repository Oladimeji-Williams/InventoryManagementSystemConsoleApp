# Inventory Management System

## Overview
This project is a simple console-based inventory management system built with C# and .NET. It allows a user to add products, view the current inventory, update product details, and remove products during a program session.

## Features

- Add a product with a name, price, and quantity
- View all products currently stored in inventory
- Update a product's name
- Update a product's price
- Update a product's quantity
- Remove a product from inventory
- Handle invalid menu selections and invalid product input

## How the Program Works
The application stores product data in memory using three parallel lists:

- `ProductNames`
- `ProductPrices`
- `ProductQuantities`

Each index across the three lists represents a single product. For example, index `0` in all three lists belongs to the same inventory item.

## Input Validation
The current program includes these validation rules:

- Product name cannot be empty or whitespace
- Product price must be a valid non-negative number
- Product quantity must be a valid non-negative integer
- Update and remove actions require at least one product in inventory
- Product selection must be within the displayed inventory range

## Main Menu Options

1. Add Product
2. Update Product
3. View Inventory
4. Remove Product
5. Exit

## Update Menu Options

1. Update Product Name
2. Update Product Price
3. Update Product Quantity
4. Back to Main Menu

## Program Structure

- `Main()` controls the main application loop and menu
- `AddProduct()` collects and validates new product data
- `UpdateProduct()` controls the update submenu
- `UpdateProductName()` updates a selected product's name
- `UpdateProductPrice()` updates a selected product's price
- `UpdateProductQuantity()` updates a selected product's quantity
- `ViewProducts()` displays all stored products
- `RemoveProduct()` removes a selected product
- `HasProduct()` checks whether inventory contains any products
- `TryGetProductIndex()` validates product selection before update or removal

## Flowchart

```mermaid
flowchart TD
    A([Start]) --> B[Initialize empty product lists]
    B --> C[Set running = true]
    C --> D{running?}

    D -->|Yes| E[Display main menu]
    E --> F{User choice}

    F -->|1 Add Product| G[Read product name, price, and quantity]
    G --> H{Input valid?}
    H -->|Yes| I[Add product to inventory]
    H -->|No| J[Show validation error]
    I --> D
    J --> D

    F -->|2 Update Product| K{Inventory has products?}
    K -->|No| L[Show 'No product in inventory']
    K -->|Yes| M[Display update menu]
    L --> D

    M --> N{Update choice}
    N -->|1 Name| O[Select product and update name]
    N -->|2 Price| P[Select product and update price]
    N -->|3 Quantity| Q[Select product and update quantity]
    N -->|4 Back| D
    N -->|Other| R[Show invalid update choice]
    R --> M

    O --> S{Valid selection and input?}
    P --> S
    Q --> S
    S -->|Yes| T[Save updated value]
    S -->|No| U[Show validation error]
    T --> M
    U --> M

    F -->|3 View Inventory| V{Inventory has products?}
    V -->|Yes| W[Display all products]
    V -->|No| L
    W --> D

    F -->|4 Remove Product| X{Inventory has products?}
    X -->|Yes| Y[Select product to remove]
    X -->|No| L
    Y --> Z{Valid product number?}
    Z -->|Yes| AA[Remove product]
    Z -->|No| AB[Show invalid product number]
    AA --> D
    AB --> D

    F -->|5 Exit| AC[Set running = false]
    F -->|Other| AD[Show invalid main menu choice]
    AD --> D

    AC --> AE([End])
```

## Pseudocode

```text
START

Create product name, price, and quantity lists
Set running to true

WHILE running is true
    Display main menu
    Get user choice

    IF choice is Add Product
        Read product name
        Validate product name
        Read product price
        Validate product price
        Read product quantity
        Validate product quantity
        Save product data

    ELSE IF choice is Update Product
        IF inventory is empty
            Display "No product in inventory"
        ELSE
            Set updating to true

            WHILE updating is true
                Display update menu
                Get update choice

                IF update choice is Update Name
                    Select product
                    Validate selected product
                    Read new name
                    Validate new name
                    Update product name

                ELSE IF update choice is Update Price
                    Select product
                    Validate selected product
                    Read new price
                    Validate new price
                    Update product price

                ELSE IF update choice is Update Quantity
                    Select product
                    Validate selected product
                    Read new quantity
                    Validate new quantity
                    Update product quantity

                ELSE IF update choice is Back
                    Set updating to false

                ELSE
                    Display invalid update option message
                END IF
            END WHILE
        END IF

    ELSE IF choice is View Inventory
        IF inventory is empty
            Display "No product in inventory"
        ELSE
            Display all products
        END IF

    ELSE IF choice is Remove Product
        IF inventory is empty
            Display "No product in inventory"
        ELSE
            Select product
            Validate selected product
            Remove product
        END IF

    ELSE IF choice is Exit
        Set running to false
        Display goodbye message

    ELSE
        Display invalid menu choice message
    END IF
END WHILE

END
```

