using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;

namespace PRG_281_Project
{
    public class Menu
    {
        private int SelectedIndex;
        private string[] Options;
        private string Prompt;
        public Menu(string prompt, string[] options)
        {
            Prompt = prompt;                //1
            Options = options;              //2
            SelectedIndex = 0;              //3
        }

        public void DisplayOptions()
        {
            Console.WriteLine(Prompt);                          //4
            for (int i = 0; i < Options.Length; i++)            //5
            {
                string currentOption = Options[i];              //6

                if (i == SelectedIndex)                         //7
                {
                    Console.ForegroundColor = ConsoleColor.Black;       //8
                    Console.BackgroundColor = ConsoleColor.White;       //9
                    Console.WriteLine($">> {currentOption} <<");        //10
                    Console.ResetColor();
                }
                else                                                    //11
                {
                    Console.ForegroundColor = ConsoleColor.White;       //12
                    Console.BackgroundColor = ConsoleColor.Black;       //13
                    Console.WriteLine($" <<{currentOption}>> ");        //14

                }
                Console.ResetColor();                                   //15
            }
        }
        public int Run()
        {
            ConsoleKey keyPressed;                                      //16
            do
            {
                Clear();                                                //17
                DisplayOptions();                                       //18
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);         //19
                keyPressed = keyInfo.Key;                               //20
                if (keyPressed == ConsoleKey.UpArrow)                   //21    //1
                {
                    SelectedIndex--;                                    //22
                    if (SelectedIndex == -1)                            //23    //2
                    {
                        SelectedIndex = Options.Length - 1;             //24
                    }
                }
                else if (keyPressed == ConsoleKey.DownArrow)            //25    //3 + //5
                {
                    SelectedIndex++;                                    //26
                    if (SelectedIndex == Options.Length)                //27    //4
                    {
                        SelectedIndex = 0;                              //28
                    }
                }
                DisplayOptions();                                       //29
            } while (keyPressed != ConsoleKey.Enter);                   //30
            return SelectedIndex;                                       //31
        }
    }
}

//Menu statements: 31

//Menu decisions: 5