using System;
using System.Collections.Generic; 
namespace Mission3;

internal class Program
{
    static void Main(string[] args)
    {



        List<FoodItem> myInventory = new List<FoodItem>();
        while (true)
        {
            string userChoice = "";
            Console.WriteLine("1: Add Food Items ");
            Console.WriteLine("2: Delete Food Items ");
            Console.WriteLine("3: Print List of Current Food Items ");
            Console.WriteLine("4: Exit the Program");
            userChoice = Console.ReadLine();
            if (userChoice == "1")
            {
                string foodName = "";

                Console.WriteLine("Please add your food item");
                foodName = Console.ReadLine();

                string categoryName = "";
                Console.WriteLine("Please enter the category");
                categoryName = Console.ReadLine();

                int quantity;
                Console.WriteLine("Please enter the quantity");
                quantity = int.Parse(Console.ReadLine());

                DateTime expirationDate;
                Console.WriteLine("Please enter the expiration date");
                expirationDate = DateTime.Parse(Console.ReadLine());

                FoodItem newItem = new FoodItem(foodName, categoryName, quantity, expirationDate);

                myInventory.Add(newItem);
                Console.WriteLine("Current Food Items: " + myInventory.Count);
            }
            else if (userChoice == "2")
            {
                string itemDeleted = "";
                Console.WriteLine("Which item would you like to delete?");
                itemDeleted =  Console.ReadLine();

                FoodItem itemToRemove = null;
                foreach (FoodItem item in myInventory)
                {
                   if (item.foodName == itemDeleted)
                       itemToRemove = item;
                }

                if (itemToRemove != null)
                {
                    myInventory.Remove(itemToRemove);
                    Console.WriteLine("Item deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Item does not exist!");
                }
            }
            else if (userChoice == "3")
            {
                foreach (FoodItem item in myInventory)
                {
                    Console.WriteLine($"Food Name: {item.foodName} Category: {item.categoryName} Quantity: {item.quantity} Expiration Date: {item.expirationDate.ToShortDateString()}");
                }
            }
            else if (userChoice == "4")
            {
                
                    break;
            }
            else
            {
                Console.WriteLine("Please enter a valid option");
            }

            

            

                
            
        }
    }
}