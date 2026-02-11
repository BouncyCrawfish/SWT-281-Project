using static System.Console;

namespace PRG_281_Project
{
    public class Base
    {
        public Base()
        {
        }

        public bool Start()
        {
            Title = "Welcome User!";        //1
            return runMainMenu();           //2
        }

        private bool runMainMenu()
        {
            Console.Clear();                //3
            string prompt = @"
        ██╗    ██╗███████╗██╗      ██████╗ ██████╗ ███╗   ███╗███████╗    ██╗   ██╗███████╗███████╗██████╗ ██╗██╗
        ██║    ██║██╔════╝██║     ██╔════╝██╔═══██╗████╗ ████║██╔════╝    ██║   ██║██╔════╝██╔════╝██╔══██╗██║██║
        ██║ █╗ ██║█████╗  ██║     ██║     ██║   ██║██╔████╔██║█████╗      ██║   ██║███████╗█████╗  ██████╔╝██║██║
        ██║███╗██║██╔══╝  ██║     ██║     ██║   ██║██║╚██╔╝██║██╔══╝      ██║   ██║╚════██║██╔══╝  ██╔══██╗╚═╝╚═╝
        ╚███╔███╔╝███████╗███████╗╚██████╗╚██████╔╝██║ ╚═╝ ██║███████╗    ╚██████╔╝███████║███████╗██║  ██║██╗██╗
         ╚══╝╚══╝ ╚══════╝╚══════╝ ╚═════╝ ╚═════╝ ╚═╝     ╚═╝╚══════╝     ╚═════╝ ╚══════╝╚══════╝╚═╝  ╚═╝╚═╝╚═╝
                                                                                                                 
                          Please use the Arrow keys to select an option then press 'ENTER':";                       //4
            string[] options = { "Log-in", "About", "Exit" };           //5
            Menu mainMenu = new Menu(prompt, options);                  //6
            int selectedIndex = mainMenu.Run();                         //7

            switch (selectedIndex)                                      //8
            {
                case 0: // Log-in                                                   //9         //1
                    Console.Clear();                                                //10
                    return true; // Return true to continue to main program         //11
                case 1: // About                                                    //12        //2
                    Console.Clear();                                                //13
                    About();                                                        //14
                    Console.ReadKey();                                              //15
                    return runMainMenu(); // Show menu again after About            //16
                case 2: // Exit                                                     //17        //3
                    Console.Clear();                                                //18
                    Exit();                                                         //19
                    return false; // Return false to exit                           //20
                default:                                                            //21        //4
                    return false;                                                   //22
            }
        }

        private void About()
        {
            Console.WriteLine("PRG281 Group IP_PM");                                //23
            Console.WriteLine("Group Members:");                                    //24
            Console.WriteLine("Michael Brian Cheyne Student Number: 604221");       //25
            Console.WriteLine("Nicholas Vronka Student Number: 601596");            //26
            Console.WriteLine("\nPress any key to return to the main menu...");     //27
        }

        private void Exit()
        {
            Console.WriteLine("\nPress any key to Exit...");                        //28
            ReadKey(true);                                                          //29
            Console.WriteLine("Thank you for using our library system!");           //30
            Thread.Sleep(2000);                                                     //31
            Environment.Exit(0);                                                    //32
        }
    }
}

//Base statements: 32

//Base Decisions: 4