class InventoryManagementSystem
{
    // Using parallel lists to store product information
    public static List<string> ProductNames = new List<string>();
    public static List<double> ProductPrices = new List<double>();
    public static List<int> ProductQuantities = new List<int>();

    // Main method to run the inventory management system
    public static void Main(string[] args)
    {
        // Flag to control the main loop
        bool running = true;

        // Main loop to display menu and handle user input
        while (running)
        {
            // Display the main menu
            Console.WriteLine("Inventory Management System");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Update Product");
            Console.WriteLine("3. View Inventory");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");
            Console.WriteLine("Enter your choice: ");

            // Handle user input and call corresponding methods
            switch (int.TryParse(Console.ReadLine(), out int choice) ? choice : 0)
            {
                case 1:
                    AddProduct();
                    break;
                case 2:
                    UpdateProduct();
                    break;
                case 3:
                    ViewProducts();
                    break;
                case 4:
                    RemoveProduct();
                    break;
                case 5:
                    running = false;
                    Console.WriteLine("Exiting the system. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    // Method to add a new product to the inventory
    public static void AddProduct()
    {
        Console.WriteLine("Enter Product Name: ");
        string? productName = Console.ReadLine()?.Trim();

        // Validate product name input
        if (string.IsNullOrWhiteSpace(productName))
        {
            Console.WriteLine("Invalid product name.");
            return;
        }

        // Validate product price input
        Console.WriteLine("Enter Product Price: ");
        if (!double.TryParse(Console.ReadLine(), out double productPrice) || productPrice < 0)
        {
            Console.WriteLine("Invalid price. Product not added.");
            return;
        }

        // Validate product quantity input
        Console.WriteLine("Enter Product Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int productQuantity) || productQuantity < 0)
        {
            Console.WriteLine("Invalid quantity. Product not added.");
            return;
        }

        // Add the new product information to the parallel lists
        ProductNames.Add(productName);
        ProductPrices.Add(productPrice);
        ProductQuantities.Add(productQuantity);
        Console.WriteLine("Product added successfully.");
    }

    // Method to update existing product information
    public static void UpdateProduct()
    {
        if (!HasProduct())
        {
            return;
        }

        // Flag to control the update loop
        bool updating = true;
        while (updating)
        {
            // Display the update menu
            Console.WriteLine("1. Update Product Name");
            Console.WriteLine("2. Update Product Price");
            Console.WriteLine("3. Update Product Quantity");
            Console.WriteLine("4. Back to Main Menu");
            Console.WriteLine("Enter your choice: ");

            // Handle user input and call corresponding update methods
            switch (int.TryParse(Console.ReadLine(), out int choice) ? choice : 0)
            {
                case 1:
                    UpdateProductName();
                    break;
                case 2:
                    UpdateProductPrice();
                    break;
                case 3:
                    UpdateProductQuantity();
                    break;
                case 4:
                    updating = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }


    // Method to update the name of a product
    public static void UpdateProductName()
    {
        if (!TryGetProductIndex("Enter the product number to update name: ", out int productIndex))
        {
            return;
        }

        Console.WriteLine("Enter the new name: ");
        string? newName = Console.ReadLine()?.Trim();

        // Validate new product name input
        if (string.IsNullOrWhiteSpace(newName))
        {
            Console.WriteLine("Invalid name. Product name not updated.");
            return;
        }

        // Update the product name in the parallel list
        ProductNames[productIndex] = newName;
        Console.WriteLine("Product name updated successfully.");
    }


    // Method to update the price of a product
    public static void UpdateProductPrice()
    {
        if (!TryGetProductIndex("Enter the product number to update price: ", out int productIndex))
        {
            return;
        }

        Console.WriteLine("Enter the new price: ");

        // Validate new product price input
        if (!double.TryParse(Console.ReadLine(), out double newPrice) || newPrice < 0)
        {
            Console.WriteLine("Invalid price. Product price not updated.");
            return;
        }

        // Update the product price in the parallel list
        ProductPrices[productIndex] = newPrice;
        Console.WriteLine("Product price updated successfully.");
    }


    // Method to update the quantity of a product
    public static void UpdateProductQuantity()
    {
        if (!TryGetProductIndex("Enter the product number to update quantity: ", out int productIndex))
        {
            return;
        }

        Console.WriteLine("Enter the new quantity: ");

        // Validate new product quantity input
        if (!int.TryParse(Console.ReadLine(), out int newQuantity) || newQuantity < 0)
        {
            Console.WriteLine("Invalid quantity. Product quantity not updated.");
            return;
        }

        // Update the product quantity in the parallel list
        ProductQuantities[productIndex] = newQuantity;
        Console.WriteLine("Product quantity updated successfully.");
    }


    // Method to view the current inventory of products
    public static void ViewProducts()
    {
        if (!HasProduct())
        {
            return;
        }

        Console.WriteLine("Product Inventory: ");

        // Loop through the parallel lists and display product information
        for (int i = 0; i < ProductNames.Count; i++)
        {
            Console.WriteLine($"{i + 1}. Product: {ProductNames[i]} - Price: {ProductPrices[i]:C2} - Quantity: {ProductQuantities[i]}");
        }
    }


    // Method to remove a product from the inventory
    public static void RemoveProduct()
    {
        if (!TryGetProductIndex("Enter the product number to remove: ", out int productIndex))
        {
            return;
        }

        // Remove the product information from the parallel lists
        ProductNames.RemoveAt(productIndex);
        ProductPrices.RemoveAt(productIndex);
        ProductQuantities.RemoveAt(productIndex);
        Console.WriteLine("Product removed successfully.");
    }


    // Helper method to check if there are any products in the inventory
    private static bool HasProduct()
    {
        if (ProductNames.Count > 0)
        {
            return true;
        }

        Console.WriteLine("No product in inventory.");
        return false;
    }


    // Helper method to get the index of a product based on user input
    private static bool TryGetProductIndex(string prompt, out int productIndex)
    {
        productIndex = -1;

        if (!HasProduct())
        {
            return false;
        }

        ViewProducts();
        Console.WriteLine(prompt);

        // Validate user input for product index
        if (int.TryParse(Console.ReadLine(), out int selectedIndex) && selectedIndex >= 1 && selectedIndex <= ProductNames.Count)
        {
            productIndex = selectedIndex - 1;
            return true;
        }

        Console.WriteLine("Invalid product number.");
        return false;
    }
}
