using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PRG_281_Project
{
    public class tests
    {
        #region xUnit_Testing
        #region Borrow_Testing

        [Fact]
        public void Borrow_ValidInput_ShouldBorrowBookSuccessfully()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string validBookTitle = "The Great Gatsby";

            // Act
            client.Borrow(clientsList, "1", validBookTitle);

            // Assert
            Assert.Contains(validBookTitle, client.BorrowedBooks);
            Assert.Equal(1, client.Borrowed);
        }

        [Fact]
        public void Borrow_DuplicateBookTitle_ShouldAddBookAgain()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string duplicateBookTitle = "Duplicate Book";

            // Act - Borrow the same book twice
            client.Borrow(clientsList, "1", duplicateBookTitle);
            client.Borrow(clientsList, "1", duplicateBookTitle);

            // Assert - Both should be added (if your system allows duplicates)
            Assert.Equal(2, client.Borrowed);
            Assert.Equal(2, client.BorrowedBooks.Count(b => b == duplicateBookTitle));
        }

        [Fact]
        public void Borrow_Testing_BellowBoundary()
        {
            //Arrange
            Client clients = new Client();
            IList<Client> clientsList = new List<Client>() {new Client("Herman", "6", "Standard")};

            //Act
            clients.Borrow(clientsList, "6", "testbook 1");
            clients.Borrow(clientsList, "6", "testbook 2");
            clients.Borrow(clientsList, "6", "testbook 3");
            clients.Borrow(clientsList, "6", "testbook 4");

            //Assert
            Assert.Equal(4, clientsList[0].BorrowedBooks.Count);
        }
        public void Borrow_Testing_OnBoundary()
        {
            //Arrange
            Client clients = new Client();
            IList<Client> clientsList = new List<Client>() {new Client("Herman", "6", "Standard")};

            //Act
            clients.Borrow(clientsList, "6", "testbook 1");
            clients.Borrow(clientsList, "6", "testbook 2");
            clients.Borrow(clientsList, "6", "testbook 3");
            clients.Borrow(clientsList, "6", "testbook 4");
            clients.Borrow(clientsList, "6", "testbook 5");

            //Assert
            Assert.Equal(5, clientsList[0].BorrowedBooks.Count);
        }
        public void Borrow_Testing_OverBoundary()
        {
            //Arrange
            Client clients = new Client();
            IList<Client> clientsList = new List<Client>() {new Client("Herman", "6", "Standard")};

            //Act
            clients.Borrow(clientsList, "6", "testbook 1");
            clients.Borrow(clientsList, "6", "testbook 2");
            clients.Borrow(clientsList, "6", "testbook 3");
            clients.Borrow(clientsList, "6", "testbook 4");
            clients.Borrow(clientsList, "6", "testbook 5");
            clients.Borrow(clientsList, "6", "testbook 6");

            //Assert
            Assert.Equal(5, clientsList[0].BorrowedBooks.Count); //The expected value remains 5, as the code should prevent more than 5 books.


        }
        #endregion

        #region Employee/Client Return Tests

        [Fact]
        public void Employee_Return_ValidInput_ShouldRemoveBookAndUpdateCount()
        {
            // Arrange
            var employee = new Employee("Test Employee", "1", "Employee", 5000);
            var employeesList = new List<Employee> { employee };
            string bookTitle = "Test Book";

            // First borrow a book
            employee.Borrow(employeesList, "1", bookTitle);
            int initialBorrowedCount = employee.Borrowed;

            // Act
            employee.Return(employeesList, "1", bookTitle);

            // Assert
            Assert.DoesNotContain(bookTitle, employee.BorrowedBooks);
            Assert.Equal(initialBorrowedCount - 1, employee.Borrowed);
        }

        [Fact]
        public void Employee_Return_AfterMaximumBooks_ShouldAllowReturning()
        {
            // Arrange
            var employee = new Employee("Test Employee", "1", "Employee", 5000);
            var employeesList = new List<Employee> { employee };

            // Borrow up to maximum
            for (int i = 1; i <= employee.Maximumbooks; i++)
            {
                employee.Borrow(employeesList, "1", $"Book {i}");
            }

            Assert.Equal(employee.Maximumbooks, employee.Borrowed);

            // Act - Return one book
            employee.Return(employeesList, "1", "Book 1");

            // Assert
            Assert.Equal(employee.Maximumbooks - 1, employee.Borrowed);
            Assert.DoesNotContain("Book 1", employee.BorrowedBooks);
        }

        [Fact]
        public void Return_WithMultipleClients_ShouldOnlyAffectTargetClient()
        {
            // Arrange
            var client1 = new Client("Client 1", "1", "VIP");
            var client2 = new Client("Client 2", "2", "Standard");
            var clientsList = new List<Client> { client1, client2 };

            string sharedBookTitle = "Shared Book";

            // Both clients borrow the same book
            client1.Borrow(clientsList, "1", sharedBookTitle);
            client2.Borrow(clientsList, "2", sharedBookTitle);

            // Act - Client 1 returns the book
            client1.Return(clientsList, "1", sharedBookTitle);

            // Assert
            Assert.DoesNotContain(sharedBookTitle, client1.BorrowedBooks);
            Assert.Contains(sharedBookTitle, client2.BorrowedBooks); // Client 2 should still have it
            Assert.Equal(0, client1.Borrowed);
            Assert.Equal(1, client2.Borrowed);
        }
        #endregion

        #region Change_ClientStatus_FromStandardToVIP
        [Fact]
        public void ChangeStatus_ValidInput_ShouldChangeStatusSuccessfully()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string validNewStatus = "VIP";

            // Act
            client.ChangeStatus(clientsList, "1", validNewStatus);

            // Assert
            Assert.Equal("VIP", client.Status);
        }

        [Fact]
        public void ChangeStatus_InvalidInput_ShouldSetInvalidStatus()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string invalidStatus = "InvalidStatus";

            // Act
            client.ChangeStatus(clientsList, "1", invalidStatus);

            // Assert
            Assert.Equal("Invalid Status", client.Status);
        }

        [Fact]
        public void ChangeStatus_EmptyInput_ShouldSetInvalidStatus()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string emptyStatus = "";

            // Act
            client.ChangeStatus(clientsList, "1", emptyStatus);

            // Assert
            Assert.Equal("Invalid Status", client.Status);
        }

        [Fact]
        public void ChangeStatus_NullInput_ShouldSetInvalidStatus()
        {
            // Arrange
            var client = new Client("Test Client", "1", "Standard");
            var clientsList = new List<Client> { client };
            string nullStatus = null;

            // Act
            client.ChangeStatus(clientsList, "1", nullStatus);

            // Assert
            Assert.Equal("Invalid Status", client.Status);
        }
        #endregion
        #endregion
    }


    
    internal class Program
    {
        enum ClientMenu
        {
            Borrow = 1,             //1
            Return = 2,             //2
            DisplayClients = 3,     //3
            ChangeStatus = 4,       //4
            AddClient = 5,          //5
            Exit = 99               //6
        }

        enum EmployeeMenu
        {
            Borrow = 1,             //1
            Return = 2,             //2
            Admin = 3,              //3
            DisplayEmployees = 4,   //4
            Exit = 99               //5
        }

        public delegate void PrintOutClientOverview(IList<Client> clientlist);

        static void Main(string[] args)
        {
            // Run the splash screen first
            Base myBase = new Base();                                                   //1
            bool shouldContinue = myBase.Start();                                       //2

            // If user selected Exit in the splash screen, don't continue
            if (!shouldContinue)                                                        //3     //1 + //2
            {
                return;                                                                 //4
            }

            // Clear console and continue with the main program
            Console.Clear();                                                            //6
            Console.WriteLine("Loading Library Management System...");                  //7
            Thread.Sleep(1000);                                                         //8
            Console.Clear();                                                            //9

            // The rest of your existing Program.cs code continues here...
            RunLibrarySystem();                                                         //10
        }

        static void RunLibrarySystem()
        {
            PrintOutClientOverview DisplayClients = Client.TotalClients;                //11
            DisplayClients += Client.TotalVIP;                                          //12
            DisplayClients += Client.TotalBorrowed;                                     //13

            #region Variables
            bool Exit = false;
            bool MenuExit = false;
            string ECchoice = "";
            string AdminChoice;
            int returning = 0;
            int borrowing = 0;
            var authLogic = new AuthenticationLogic();
            string newStatus;
            int salaryChange;
            int currentindex;
            string name;
            string empBook;
            string empId;
            string clientId;
            string clientBook;
            bool AdminAccess = false;
            ClientMenu ClientChoice;
            EmployeeMenu EmployeeChoice;
            #endregion

            Employee employees = new Employee();                                        //14
            Client clients = new Client();                                              //15

            #region Mock data
            IList<Employee> employeesList = new List<Employee>()
            {
            new Employee("Bob", "1", "Employee", 5000),
            new Employee("Wahyuni", "2", "Employee", 6500),
            new Employee("Daniela", "3", "Employee", 6000),
            new Employee("Yoan", "4", "Employee", 5500),
            new Employee("Epiphany", "5", "Employee", 7000),
            };

            IList<Client> clientsList = new List<Client>()
            {
            new Client("Herman", "6", "VIP"),
            new Client("Hasan", "7", "VIP"),
            new Client("Thapelo", "8", "VIP"),
            new Client("Cristina", "9", "VIP"),
            new Client("Amatus", "10", "VIP"),
            new Client("Charlize", "12", "Standard"),
            new Client("Luba", "13", "Standard"),
            new Client("Misty", "14", "Standard"),
            new Client("Olga", "15", "Standard"),
            new Client("Goda", "16", "Standard"),
            new Client("Makena", "17", "Standard"),
            new Client("Barret", "18", "Standard"),
            new Client("Bodie", "19", "Standard"),
            new Client("Suzan", "20", "Standard"),
            new Client("Curtis", "21", "Standard"),
            new Client("Soma", "22", "Standard"),
            new Client("Averi", "23", "Standard"),
            new Client("Tracee", "24", "Standard"),
            new Client("Watson", "25", "Standard"),
            new Client("Myla", "26", "dum dum"),
            };
            #endregion

            while (Exit == false)                                                       //16
            {
                #region MainMenu/Password system
                Console.WriteLine("Library Management System");                         //17
                Console.WriteLine("--------------------");                              //18

                try
                {
                    Console.WriteLine("\nSelect access level:");                        //19
                    Console.WriteLine("1. Guest");                                      //20
                    Console.WriteLine("2. Employee");                                   //21
                    Console.WriteLine("3. Admin");                                      //22
                    Console.WriteLine("4. Exit");                                       //23
                    Console.Write("Choice: ");                                          //24
                    string decision = Console.ReadLine();                               //25
                    Console.WriteLine("--------------------");                          //26

                    switch (decision)                                                   //27
                    {
                        case "1":                                                       //28        //3
                            if (authLogic.AuthoriseGuestUser())                         //29
                            {
                                ECchoice = "c";                                         //30
                            }
                            break;                                                      //31
                        case "2":                                                       //32        //4
                            if (authLogic.AuthoriseEmployee())                          //33
                            {
                                ECchoice = "e";                                         //34
                            }
                            break;                                                      //35
                        case "3":                                                       //36        //5
                            if (authLogic.AuthoriseAdminUser())                         //37
                            {
                                ECchoice = "e";                                         //38
                                AdminAccess = true;                                     //39
                            }
                            break;                                                      //40
                        case "4":                                                       //41        //6
                            Console.WriteLine("Goodbye!");                              //42
                            Environment.Exit(0);                                        //43
                            break;                                                      //44
                        default:                                                        //45        //7
                            Console.WriteLine("Invalid choice. Please select 1-4.");    //46
                            break;                                                      //47
                    }
                }
                catch (Exception ex)                                                    //48
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");   //49
                    Console.WriteLine("Returning to main menu...");                     //50
                }
                #endregion

                #region Employee Menu
                if (ECchoice == "e")                                                    //51            //8 + //9
                {
                    while (MenuExit == false)                                               //52
                    {
                        Console.Clear();                                                
                        Console.WriteLine("==============");
                        foreach (EmployeeMenu item in Enum.GetValues(typeof(EmployeeMenu))) //53
                        {
                            Console.WriteLine($"For {item} press {(int)item}");             //54
                        }
                        Console.WriteLine("==============");                                //55

                        try                                                                 //56
                        {
                            EmployeeChoice = (EmployeeMenu)int.Parse(Console.ReadLine());   //57
                            Console.WriteLine(EmployeeChoice);                              //58

                            switch (EmployeeChoice)                                         //59
                            {
                                case EmployeeMenu.Borrow:                                   //60        //10
                                    Console.Write("Enter Employee ID: ");                   //61
                                    empId = Console.ReadLine();                             //62
                                    if (employees.FindIndex(employeesList, empId) != -1)    //63        //11
                                    {
                                        Console.Write("Enter book title to borrow: ");      //64
                                        empBook = Console.ReadLine();                       //65
                                        employees.Borrow(employeesList, empId, empBook);    //66
                                    }
                                    else                                                    //67        //12
                                    {
                                        Console.WriteLine("This is not a valid ID. Please try again.");     //68
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //69
                                    Console.ReadKey();                                                      //70
                                    break;                                                                  //71

                                case EmployeeMenu.Return:                                                   //72        //13
                                    Console.Write("Enter Employee ID: ");                                   //73
                                    empId = Console.ReadLine();                                             //74
                                    if (employees.FindIndex(employeesList, empId) != -1)                    //75        //14
                                    {
                                        Console.Write("Enter book title to return: ");                      //76
                                        empBook = Console.ReadLine();                                       //77
                                        employees.Return(employeesList, empId, empBook);                    //78
                                    }
                                    else                                                                                //15
                                    {
                                        Console.WriteLine("This is not a valid ID. Please try again.");     //79
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //80
                                    Console.ReadKey();                                                      //81
                                    break;                                                                  //82

                                case EmployeeMenu.DisplayEmployees:                                         //83        //16
                                    employees.DisplayEmployees(employeesList);                              //84
                                    Console.WriteLine("\nPress any key to continue...");                    //85
                                    Console.ReadKey();                                                      //86
                                    break;                                                                  //87

                                case EmployeeMenu.Admin:                                                    //87        //17
                                    if (AdminAccess == true)                                                //87        //18
                                    {
                                        Console.WriteLine("Do you wish to change salary\nDisplay Details?\n'Salary' to change a salary 'Display' to display details"); //88
                                        AdminChoice = Console.ReadLine();                                   //89
                                        AdminChoice = AdminChoice.ToLower();                                //90

                                        if (AdminChoice == "salary")                                        //91        //20
                                        {
                                            Console.Write("Enter Employee ID: ");                           //92
                                            empId = Console.ReadLine();                                     //93
                                            Console.Write("Enter the salary change: ");                     //94

                                            try                                                             //95
                                            {
                                                salaryChange = int.Parse(Console.ReadLine());               //96
                                                employees.ChangeSalary(employeesList, empId, salaryChange); //97
                                            }
                                            catch (Exception)                                               //98
                                            {
                                                Console.WriteLine("Error: input was most likely not an integer value.");   //99
                                            }
                                        }
                                        else if (AdminChoice == "display")                                  //100           //21
                                        {
                                            employees.DisplayEmployees(employeesList);                      //101
                                        }
                                        else                                                                                //22
                                        {
                                            Console.WriteLine("Invalid input. Try again");                  //102
                                        }
                                    }
                                    else                                                                                //19
                                    {
                                        Console.WriteLine("You do not have admin privileges.");             //103
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //104
                                    Console.ReadKey();                                                      //105
                                    break;                                                                  //106

                                case EmployeeMenu.Exit:                                                     //107       //23
                                    MenuExit = true;                                                        //108
                                    break;                                                                  //109

                                default:                                                                    //110       //24
                                    break;                                                                  //111
                            }
                        }
                        catch                                                                               //112
                        {
                            Console.Clear();                                                                //113
                            Console.WriteLine("Invalid input, try again");                                  //114
                        }
                    }
                }
                #endregion

                #region Client menu
                else if (ECchoice == "c")                                                                   //115       //25
                {
                    while (MenuExit == false)                                                               //116
                    {
                        Console.Clear();                                                                    //117
                        Console.WriteLine("==============");                                                //118
                        foreach (ClientMenu item in Enum.GetValues(typeof(ClientMenu)))                     //119
                        {
                            Console.WriteLine($"For {item} press {(int)item}");                             //120
                        }
                        Console.WriteLine("==============");                                                //121

                        try                                                                                 //122
                        {
                            ClientChoice = (ClientMenu)int.Parse(Console.ReadLine());                       //123
                            Console.WriteLine(ClientChoice);                                                //124

                            switch (ClientChoice)                                                           //125
                            {
                                case ClientMenu.Borrow:                                                     //126       //26
                                    Console.Write("Enter Client ID: ");                                     //127
                                    clientId = Console.ReadLine();                                          //128
                                    if (clients.FindIndex(clientsList, clientId) != -1)                     //129       //27
                                    {
                                        Console.Write("Enter book title to borrow: ");                      //130
                                        clientBook = Console.ReadLine();                                    //131
                                        clients.Borrow(clientsList, clientId, clientBook);                  //132
                                    }
                                    else                                                                                //28
                                    {
                                        Console.WriteLine("This is not a valid ID. Please try again.");     //133
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //134
                                    Console.ReadKey();                                                      //135
                                    break;                                                                  //136

                                case ClientMenu.Return:                                                     //137       //29
                                    Console.Write("Enter Client ID: ");                                     //138
                                    clientId = Console.ReadLine();                                          //139
                                    if (clients.FindIndex(clientsList, clientId) != -1)                     //140       //30
                                    {
                                        Console.Write("Enter book title to return: ");                      //141
                                        clientBook = Console.ReadLine();                                    //142
                                        clients.Return(clientsList, clientId, clientBook);                  //143
                                    }
                                    else                                                                                //31
                                    {
                                        Console.WriteLine("This is not a valid ID. Please try again.");     //144
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //145
                                    Console.ReadKey();                                                      //146
                                    break;                                                                  //147

                                case ClientMenu.ChangeStatus:                                                           //32
                                    Console.Write("Enter Client ID: ");                                     //148
                                    clientId = Console.ReadLine();                                          //149
                                    if (clients.FindIndex(clientsList, clientId) != -1)                     //150       //33
                                    {
                                        Console.Write("Enter new Status: ");                                //151
                                        newStatus = Console.ReadLine();                                     //152
                                        clients.ChangeStatus(clientsList, clientId, newStatus);             //153
                                    }
                                    else                                                                                //34
                                    {
                                        Console.WriteLine("This is not a valid ID. Please try again.");     //154
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //155
                                    Console.ReadKey();                                                      //156
                                    break;                                                                  //157

                                case ClientMenu.DisplayClients:                                             //158       //35
                                    clients.LoadBar();                                                      //159
                                    Thread.Sleep(3000);                                                     //160
                                    DisplayClients(clientsList);                                            //161
                                    Console.ReadKey();                                                      //162
                                    break;                                                                  //163

                                case ClientMenu.AddClient:                                                  //165       //36
                                    Console.Write("Enter new client ID: ");                                 //166
                                    clientId = Console.ReadLine();                                          //167
                                    currentindex = clients.FindIndex(clientsList, clientId);                //168
                                    if (currentindex == -1)                                                 //169       //37
                                    {
                                        Console.Write("Enter new client name: ");                           //170
                                        name = Console.ReadLine();                                          //171
                                        Console.Write("Enter new client Status: ");                         //172
                                        newStatus = Console.ReadLine();                                     //173

                                        clients.AddClient(clientsList, name, clientId, newStatus);          //174
                                        Console.WriteLine("new client has been registered.");               //175
                                    }
                                    else                                                                                //38
                                    {
                                        Console.WriteLine("This ID is already taken.");                     //176
                                    }
                                    Console.WriteLine("\nPress any key to continue...");                    //177
                                    Console.ReadKey();                                                      //178
                                    break;                                                                  //179

                                case ClientMenu.Exit:                                                       //180       //39                                      
                                    MenuExit = true;                                                        //181  
                                    break;                                                                  //182  

                                default:                                                                    //183       //40
                                    break;                                                                  //184  
                            }
                        }
                        catch                                                                               //185 
                        {
                            Console.Clear();                                                                //186 
                            Console.WriteLine("Invalid input, try again");                                  //187 
                        }
                    }
                }
                #endregion

                else if (ECchoice == "exit")                                    //188                                   //41
                {
                    Exit = true;                                                //189 
                }
                else                                                                                                    //42
                {
                    Console.WriteLine($"{ECchoice} is not a valid option. please try again");   //190 
                    Console.WriteLine($"Press any key to continue");                            //191
                    Console.ReadKey();
                }
                ECchoice = "";                                                  //192 
                MenuExit = false;                                               //193 
                Console.Clear();                                                //194 
            }
        }


    }

    
}


//main program statements: 197
//password system statements: 66
//employee statements: 43
//client statements: 38
//Person statements: 37
//Menu statements: 31
//Base statements: 32




//Main Program decisions: 42
//password decisions: 6
//Person decisions: 6
//Menu decisions: 5
//employee decisions: 12
//client decisions: 10
//Base Decisions: 4
