using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PRG_281_Project
{
    abstract class Person
    {
        public List<string> borrowedBooks = new List<string>();

        public List<string> BorrowedBooks
        {
            get { return borrowedBooks; }       //1
            set { borrowedBooks = value; }      //2
        }

        string name;
        string id;
        string status;
        int borrowed;


        public Person() { }

        public Person(string Name, string ID, string Status)
        {
            this.Name = Name;               //3
            this.ID = ID;                   //4
            this.Status = Status;           //5
        }


        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string ID
        {
            get { return id; }
            set { id = value; }
        }
        public string Status
        {
            get { return status; }
            set
            {
                if (value == "Standard" || value == "VIP" || value == "Employee")   //6     //1
                {
                    status = value;                                                 //7
                }
                else                                                                        //2
                {
                    status = "Invalid Status";                                      //8
                }

            }
        }

        public int Maximumbooks
        {
            get
            {
                if (status == "Standard")                                           //9     //3
                {
                    return 5;                                                       //10
                }
                else if (status == "VIP")                                           //11    //4
                {
                    return 25;                                                      //12
                }
                else if (status == "Employee")                                      //13    //5
                {
                    return 10;                                                      //14
                }
                else                                                                        //6
                {
                    return 0;                                                       //15
                }
            }
        }
        // no setter as it is a read only.


        public int Borrowed
        {
            get { return borrowed; }
            set { borrowed = value; }
        }

        protected void ShowReturnThanks(string bookTitle)
        {
            Console.WriteLine("\n=== RETURN NOTIFICATION ===");                         //16
            Console.WriteLine($"Thank you {Name} for returning '{bookTitle}'!");        //17
            Console.WriteLine($"You now have {Borrowed} book(s) left to return.");      //18
            Console.WriteLine("We appreciate you keeping our library organised!");      //19
            Console.WriteLine("===========================\n");                         //20
        }

        public void LoadBar()
        {
            Console.WriteLine("Loading");                           //21
            Thread bar = new Thread(LoadProgress);                  //22
            Thread Num = new Thread(LoadPersentage);                //23
            Num.Start();                                            //24
            Thread.Sleep(50);                                       //25
            bar.Start();                                            //26
        }
        public void LoadProgress()
        {
            Console.SetCursorPosition(0, 5);                        //27
            for (int i = 0; i <= 25; i++)                           //28
            {
                Console.SetCursorPosition(0 + i, 11);               //29
                Console.Write("■");                                 //30
                Thread.Sleep(100);                                  //31
            }
            Console.SetCursorPosition(0, 12);                       //32
        }
        public void LoadPersentage()
        {
            for (int i = 0; i <= 25; i++)                           //33
            {
                Console.SetCursorPosition(28, 11);                  //34
                Console.Write((i * 4) + "%");                       //35
                Thread.Sleep(100);                                  //36
            }
            Console.SetCursorPosition(0, 12);                       //37
        }


    }
}

//Person statements: 37

//Person decisions: 6