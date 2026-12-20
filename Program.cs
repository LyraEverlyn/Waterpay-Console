using System;
using System.Collections.Generic;
namespace WaterPay {
    class Program {
        static List<string> CustomerName = new List<string>();
        static List<int> CustomerType = new List<int>();
        static List<int> CustomerId = new List<int>();
        static List<int> LastMonth = new List<int>();
        static List<int> ThisMonth = new List<int>();
        static List<double> WaterPrice = new List<double>();

        static int CustomerIndex = 0;

        static double getWaterPrice(int customerType, int lastMonth, int thisMonth) {
            int consumed = thisMonth - lastMonth;
            int price = 0;

            if (customerType == 1) {
                if (consumed >= 0 && consumed <= 10) {
                    price = consumed * 5973;
                }
                else if (consumed >= 10 && consumed <= 20) {
                    price = consumed * 7052;
                }
                else if (consumed >= 20 && consumed <= 30) {
                    price = consumed * 8699;
                }
                else {
                    price = consumed * 15929;
                }
            }
            else if (customerType == 2) {
                price = consumed * 9955;
            }
            else if (customerType == 3) {
                price = consumed * 11615;
            }
            else if (customerType == 4) {
                price = consumed * 22068;
            }
            double tax = price / 100 * 20; //VAT and environmental protection total 20%.
            double plusedTAX = price + tax; 
            return plusedTAX;
        }

        static void createNewCustomer() {
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Do you want to create a new customer ?");
            Console.Write("Enter 'y' to continute or any key to cancel: ");
            string confirm = Console.ReadLine();
            if (confirm == "y" || confirm == "Y") {
                Console.Write("Input customer name: ");
                CustomerName.Add(Console.ReadLine());

                Console.WriteLine("--- List of type ---");
                Console.WriteLine("1. Household");
                Console.WriteLine("2. Administrative agency, public services");
                Console.WriteLine("3. Production units");
                Console.WriteLine("4. Business services ");
                Console.WriteLine("------------------------------------");

                bool isCorrectInputType = false;
                while (isCorrectInputType == false) {
                    Console.Write("Input type of customer (Enter a number 1 - 4): ");
                    int type;
                    bool isCorrectType = int.TryParse(Console.ReadLine(), out type);

                    if (isCorrectType == true && type >= 1 && type <= 4) {
                        CustomerType.Add(type);
                        isCorrectInputType = true;
                    }
                    else {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                    }
                }

                bool isCorrectInputWaterIndex = false;
                while (isCorrectInputWaterIndex == false) {
                    Console.Write("Input last month’s water meter readings: ");
                    int lastMonth;
                    bool isLastMonthTrueType = int.TryParse(Console.ReadLine(), out lastMonth);

                    Console.Write("Input this month’s water meter readings: ");
                    int thisMonth;
                    bool isThisMonthTrueType = int.TryParse(Console.ReadLine(), out thisMonth);

                    if (isLastMonthTrueType == true && isThisMonthTrueType == true) {
                        LastMonth.Add(lastMonth);
                        ThisMonth.Add(thisMonth);
                        isCorrectInputWaterIndex = true;
                    }
                    else {
                        Console.WriteLine("Invalid input. Please enter integer number.");
                    }
                }

                CustomerId.Add(CustomerIndex);
                WaterPrice.Add(getWaterPrice(CustomerType[CustomerIndex], LastMonth[CustomerIndex], ThisMonth[CustomerIndex]));

                Console.WriteLine($"ID: {CustomerId[CustomerIndex]}, Name: {CustomerName[CustomerIndex]}, Type: {CustomerType[CustomerIndex]}, Last month: {LastMonth[CustomerIndex]}, This month: {ThisMonth[CustomerIndex]}, Consumed: {ThisMonth[CustomerIndex] - LastMonth[CustomerIndex]}, Total water bill: {WaterPrice[CustomerIndex]} VND");
                CustomerIndex = CustomerIndex + 1;
                Console.WriteLine("Finished creating customer information");                
                quickAccess();
            }
            else {
                Console.WriteLine("Canceled creating new customers");
                quickAccess();
            }
        }

        static void searchCustomer() {
            Console.WriteLine("------------------------------------");
            if (CustomerIndex == 0) {
                Console.WriteLine("There are no customers yet");
                quickAccess();
            }

            Console.Write("Enter name or id: ");
            string inputData = Console.ReadLine();
            bool isFound = false;
            int id;
            bool isNumber = int.TryParse(inputData, out id);
            
            for (int i = 0; i < CustomerIndex; i++) {
                if (CustomerName[i].Contains(inputData) || isNumber == true && CustomerId[i] == id) {
                    Console.WriteLine($"ID: {CustomerId[i]}, Name: {CustomerName[i]}, Type: {CustomerType[i]}, Last month: {LastMonth[i]}, This month: {ThisMonth[i]}, Consumed: {ThisMonth[i] - LastMonth[i]}, Total water bill: {WaterPrice[i]}VND");
                    isFound = true;
                }
            }
            if (!isFound) {
                Console.WriteLine($"Not found '{inputData}' ");
            }
            quickAccess();
        }

        static void updateCustomerInvoices() {
            Console.WriteLine("------------------------------------");
            if (CustomerIndex == 0) {
                Console.WriteLine("There are no customers yet");
                quickAccess();
            }

            Console.Write("Enter customer id to continute: ");
            string inputData = Console.ReadLine();
            bool isFound = false;
            int id;
            bool isNumber = int.TryParse(inputData, out id);            

            for (int i = 0; i < CustomerIndex; i++) {
                if (isNumber == true && CustomerId[i] == id) {
                    Console.WriteLine($"Found: ID: {CustomerId[i]} - Type: {CustomerType[i]} - Name: {CustomerName[i]}");
                    isFound = true;
                    Console.WriteLine("Which one do you want to update ?");
                    Console.WriteLine("1. Name");
                    Console.WriteLine("2. Type");
                    Console.WriteLine("3. Last month and this month data");
                    Console.Write("Enter key (1 - 3) or any key to cancel edit: ");
                    string editKey = Console.ReadLine();

                    if (editKey == "1") {
                        Console.Write("Enter new name: ");
                        CustomerName[i] = Console.ReadLine();
                        Console.WriteLine($"ID: {CustomerId[i]}, Name: {CustomerName[i]}, Type: {CustomerType[i]}, Last month: {LastMonth[i]}, This month: {ThisMonth[i]}, Consumed: {ThisMonth[i] - LastMonth[i]}, Total water bill: {WaterPrice[i]} VND");
                        Console.WriteLine("Saved changes");
                    }
                    else if (editKey == "2") {
                        bool isCompletedEditKey2 = false;
                        while (isCompletedEditKey2 == false) {
                            Console.Write("Input new type of customer (Enter a number 1 - 4): ");
                            int type;
                            bool isCorrectType = int.TryParse(Console.ReadLine(), out type);

                            if (isCorrectType == true && type >= 1 && type <= 4) {
                                CustomerType[i] = type;
                                WaterPrice[i] = getWaterPrice(CustomerType[i], LastMonth[i], ThisMonth[i]);
                                Console.WriteLine($"ID: {CustomerId[i]}, Name: {CustomerName[i]}, Type: {CustomerType[i]}, Last month: {LastMonth[i]}, This month: {ThisMonth[i]}, Consumed: {ThisMonth[i] - LastMonth[i]}, Total water bill: {WaterPrice[i]} VND");
                                Console.WriteLine("Saved changes");
                                isCompletedEditKey2 = true;
                            }
                            else {
                                Console.WriteLine("Error input, canceled editing.");
                                isCompletedEditKey2 = true;
                            }
                        }
                    }
                    else if (editKey == "3") {
                        bool isCompletedEditKey3 = false;
                        while (isCompletedEditKey3 == false) {
                            Console.Write("Input last month’s water meter readings: ");
                            int lastMonth;
                            bool isLastMonthTrueType = int.TryParse(Console.ReadLine(), out lastMonth);

                            Console.Write("Input this month’s water meter readings: ");
                            int thisMonth;
                            bool isThisMonthTrueType = int.TryParse(Console.ReadLine(), out thisMonth);

                            if (isLastMonthTrueType == true && isThisMonthTrueType == true) {
                                LastMonth[i] = lastMonth;
                                ThisMonth[i] = thisMonth;
                                WaterPrice[i] = getWaterPrice(CustomerType[i], LastMonth[i], ThisMonth[i]);
                                Console.WriteLine($"ID: {CustomerId[i]}, Name: {CustomerName[i]}, Type: {CustomerType[i]}, Last month: {LastMonth[i]}, This month: {ThisMonth[i]}, Consumed: {ThisMonth[i] - LastMonth[i]}, Total water bill: {WaterPrice[i]} VND");
                                Console.WriteLine("Saved changes");
                                isCompletedEditKey3 = true;
                            }
                            else {
                                Console.WriteLine("Error input, canceled editing.");
                                isCompletedEditKey3 = true;
                            }
                        }
                    }
                    else {
                        Console.WriteLine("Canceled editing");
                    }
                }
            }

            if (isNumber == false) {
                Console.WriteLine("Error input data type");
            }

            if (!isFound) {
                Console.WriteLine($"Not found '{inputData}', canceled editing ");
            }
            quickAccess();
        }

        static void quickAccess() {
            Console.WriteLine("------------------------------------");
            Console.Write("Press (1 - 3) for quick operation and any key to view command list ");
            string key = Console.ReadLine();
            if (key == "1") { createNewCustomer(); }
            else if (key == "2") { searchCustomer(); }
            else if (key == "3") { updateCustomerInvoices(); }
            else { sendMenuList(); }
        }

        static void sendMenuList() {
            Console.WriteLine("--- List of commands ---");
            Console.WriteLine("1. Add a new customer.");
            Console.WriteLine("2. Search customer");
            Console.WriteLine("3. Update customer invoices");

            Console.Write("Enter a number (1 - 3): ");
            string option = Console.ReadLine();

            switch (option) {
                case "1":
                    Console.WriteLine("Selected 'Add a new customer'");
                    createNewCustomer();
                    break;
                case "2":
                    Console.WriteLine("Selected 'Search customer'");
                    searchCustomer();
                    break;
                case "3":
                    Console.WriteLine("Selected 'Update customer invoices'");
                    updateCustomerInvoices();
                    break;
                default:
                    Console.WriteLine($"Key '{option}' does not exist. Please try again");
                    sendMenuList();
                    break;
            }
        }
        static void Main(string[] args) {
            sendMenuList();
        }
    }
}
