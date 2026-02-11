using System;
using System.Collections.Generic;
using System.Threading;

public class AuthenticationLogic
{
    private const int TotalAdminAttempts = 3;                           //1  
    private const int TotalEmployeeAttempts = 3;                        //2

    // Delegate for password validation
    private delegate bool PasswordValidator(string inputPassword, string correctPassword);

    // Password validation method using the built-in delegate
    private bool ValidatePassword(string inputPassword, string correctPassword, PasswordValidator validator)
    {
        return validator(inputPassword, correctPassword);               //3
    }

    // Default password validation (is case-sensitive)
    private bool DefaultPasswordValidation(string input, string correct)
    {
        return input == correct;                                        //4
    }

    private static void DisplayExitCountDownMessage()
    {
        Console.Write("\nClosing Console Application ");                //5
        for (int i = 3; i > 0; i--)                                     //6         
        {
            Console.Write(i);
            for (int j = 0; j < 3; j++)                                 //7
            {
                Thread.Sleep(200);                                      //8
                Console.Write(".");                                     //9
            }
            Thread.Sleep(200);                                          //10
        }
        Console.WriteLine("");                                          //11
        Console.ForegroundColor = ConsoleColor.Green;                   //12
        Console.WriteLine("HAVE A GREAT DAY, USER!!");                  //13
        Console.ResetColor();                                           //14
        Thread.Sleep(1000);                                             //15
        Environment.Exit(0);                                            //16
    }

    private void DisplayError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;                     //17
        Console.WriteLine(message);                                     //18
        Console.ResetColor();                                           //19
    }

    // Authorisation for Guest User in system
    public bool AuthoriseGuestUser()
    {
        PasswordValidator validator = DefaultPasswordValidation;        //20
        Console.Clear();                                                //21
        Console.WriteLine("GUEST ACCESS");                              //22
        Console.WriteLine("------------");                              //23
        Console.Write("Password: ");                                    //24
        string password = Console.ReadLine();                           //25

        if (ValidatePassword(password, "Guest1234", validator))         //26        //1 + //2
        {
            Console.WriteLine("Guest access granted!");                 //27
            return true;                                                //28
        }

        DisplayError("Invalid guest password.");                        //29
        return false;                                                   //30
    }



    //Authorisation for Employee and Admin User used in delegate
    public bool AuthoriseEmployee()
    {
        int attempts = 0;                                               //31
        PasswordValidator validator = DefaultPasswordValidation;        //32

        var employeePasswords = new Dictionary<string, string>
    {
        {"EmpPass1001", "1"},  // password, employee ID                 //33
        {"EmpPass1002", "2"},                                           //34
        {"EmpPass1003", "3"},                                           //35
        {"EmpPass1004", "4"}                                            //36
    };

        while (attempts < TotalEmployeeAttempts)                        //37
        {
            Console.Clear();                                            //38
            Console.WriteLine($"EMPLOYEE ACCESS (Attempt {attempts + 1} of {TotalEmployeeAttempts})");      //39
            Console.WriteLine("---------------------");                                                     //40
            Console.Write("Password: ");                                                                    //41                                                
            string password = Console.ReadLine();                                                           //42

            if (employeePasswords.TryGetValue(password, out string employeeId))                             //43        //3 + //4
            {
                Console.WriteLine("Employee access granted!");                                              //44
                return true;                                                                                //45
            }

            attempts++;                                                                                     //46
            DisplayError($"Invalid password. Attempts remaining: {TotalEmployeeAttempts - attempts}");      //47
        }

        DisplayError("Maximum employee login attempts reached.");                                           //48
        DisplayExitCountDownMessage();                                                                      //49
        return false;                                                                                       //50
    }


    public bool AuthoriseAdminUser()
    {
        int attempts = 0;                                                                                   //51
        PasswordValidator validator = DefaultPasswordValidation;                                            //52

        while (attempts < TotalAdminAttempts)                                                               //53
        {
            Console.Clear();                                                                                //54
            Console.WriteLine($"ADMIN ACCESS (Attempt {attempts + 1} of {TotalAdminAttempts})");            //55
            Console.WriteLine("------------------");                                                        //56
            Console.Write("Password: ");                                                                    //57
            string password = Console.ReadLine();                                                           //58

            if (ValidatePassword(password, "AdminPass1234", validator))                                     //59        //5 + //6
            {
                Console.WriteLine("Admin access granted!");                                                 //60
                return true;                                                                                //61
            }

            attempts++;                                                                                     //62
            DisplayError($"Invalid admin password. Attempts remaining: {TotalAdminAttempts - attempts}");   //63
        }

        DisplayError("Maximum admin login attempts reached.");                                              //64
        DisplayExitCountDownMessage();                                                                      //65
        return false;                                                                                       //66
    }
}

//password system statements: 66

//password decisions: 6