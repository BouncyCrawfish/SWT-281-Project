using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PRG_281_Project
{


    internal class Client : Person, IAddClient
    {

        public Client() : base() { }
        public Client(string Name, string ID, string Status) : base(Name, ID, Status)
        {
            this.Name = Name;               //1
            this.ID = ID;                   //2
            this.Status = Status;           //3
        }



        public int FindIndex(IList<Client> list, string ID)  //---- finds index using the ID
        {
            for (int i = 0; i < list.Count; i++)        //4
            {
                if (list[i].ID == ID)                   //5     //1 + //2
                {
                    return i;                           //6
                }
            }
            return -1;                                  //7
        }


        public void Borrow(IList<Client> clientlist, string ID, string bookTitle)
        {
            int ItemIndex = FindIndex(clientlist, ID);                              //8
            var client = clientlist[ItemIndex];                                     //9

            try                                                                     //10
            {
                if (string.IsNullOrWhiteSpace(bookTitle))                           //11     //3 + //4
                {
                    throw new ArgumentException("Book title cannot be empty");      //12
                }

                if (client.BorrowedBooks.Count >= client.Maximumbooks)              //13     //5 + //6
                {
                    throw new InvalidOperationException($"Cannot borrow more than {client.Maximumbooks} books");     //14
                }

                client.BorrowedBooks.Add(bookTitle);                                //15
                client.Borrowed = client.BorrowedBooks.Count;                       //16
                Console.WriteLine($"{client.Name} has successfully borrowed '{bookTitle}'");                                 //17
                Console.WriteLine($"Total books borrowed: {client.Borrowed}/{client.Maximumbooks}");                         //18
            }
            catch (Exception ex)                                                    //19
            {
                Console.WriteLine($"Error: {ex.Message}");                          //20
            }
        }



        public void Return(IList<Client> clientlist, string ID, string bookTitle)
        {
            int ItemIndex = FindIndex(clientlist, ID);                              //21
            var client = clientlist[ItemIndex];                                     //22

            try
            {
                if (string.IsNullOrWhiteSpace(bookTitle))                           //23     //7 + //8
                {
                    throw new ArgumentException("Book title cannot be empty");      //24
                }

                if (!client.BorrowedBooks.Contains(bookTitle))                      //25     //9 + //10
                {
                    throw new InvalidOperationException($"'{bookTitle}' not found in borrowed books");    //26
                }

                client.BorrowedBooks.Remove(bookTitle);                             //27
                client.Borrowed = client.BorrowedBooks.Count;                       //28

                // ADD THIS LINE - Show thank you message
                client.ShowReturnThanks(bookTitle);                                 //29

                Console.WriteLine($"{client.Name} has successfully returned '{bookTitle}'");            //30
                Console.WriteLine($"Total books borrowed: {client.Borrowed}/{client.Maximumbooks}");    //31
            }
            catch (Exception ex)                                                    //32
            {
                Console.WriteLine($"Error: {ex.Message}");                          //33
            }
        }

        public void ChangeStatus(IList<Client> clientlist, string ID, string NewStatus) // ---- we will not use interface to show methods being used straight from the class
        {
            int ItemIndex = FindIndex(clientlist, ID);                              //34
            var OldStatus = clientlist[ItemIndex].Status;                           //35
            clientlist[ItemIndex].Status = NewStatus;                               //36
            Console.WriteLine($"The old status was: {OldStatus}. Current status is: {clientlist[ItemIndex].Status}");   //37
        }



        #region Display Clients Methods
        public static void TotalClients(IList<Client> clientlist)
        {
            int total = 0;
            foreach (var client in clientlist)
            {
                total++;
            }
            Console.WriteLine($"The library has a total of {total} registered clients.");
        }

        public static void TotalVIP(IList<Client> clientlist)
        {
            int total = 0;
            foreach (var client in clientlist)
            {
                if (client.Status == "VIP")
                {
                    total++;
                }
            }
            Console.WriteLine($"The library has a total of {total} registered VIP clients.");
        }

        public static void TotalBorrowed(IList<Client> clientlist)
        {
            int total = 0;
            foreach (var client in clientlist)
            {
                total += client.Borrowed;
            }
            Console.WriteLine($"The library has a total of {total} known books borrowed by clients.");
        }

        #endregion





        public void AddClient(IList<Client> clientlist, string Name, string ID, string Status)
        {
            clientlist.Add(new Client { Name = Name, ID = ID, Status = Status });   //38
        }


    }
}


//client statements: 38
//client decisions: 10