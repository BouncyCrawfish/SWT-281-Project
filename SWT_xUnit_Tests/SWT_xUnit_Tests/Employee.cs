using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PRG_281_Project
{
    internal class Employee : Person
    {
        int salary;

        public Employee() : base() { }
        public Employee(string Name, string ID, string Status, int Salary) : base(Name, ID, Status)
        {
            this.Name = Name;                               //1
            this.ID = ID;                                   //2                       
            this.Status = Status;                           //3
            this.Salary = Salary;                           //4
        }


        public int Salary
        {
            get { return salary; }              
            set { salary = value; }             
        }
        public int FindIndex(IList<Employee> employeelist, string ID)  //---- finds index using the ID
        {
            for (int i = 0; i < employeelist.Count; i++)    //5
            {
                if (employeelist[i].ID == ID)               //6        //1 + //2
                {
                    return i;                               //7
                }
            }
            return -1;                                      //8
        }






        public void Borrow(IList<Employee> employeelist, string ID, string bookTitle)
        {
            int ItemIndex = FindIndex(employeelist, ID);                                                            //9
            var employee = employeelist[ItemIndex];                                                                 //10

            try                                                                                                     //11
            {
                if (string.IsNullOrWhiteSpace(bookTitle))                                                           //12        //3 + //4
                {
                    throw new ArgumentException("Book title cannot be empty");                                      //13
                }

                if (employee.BorrowedBooks.Count >= employee.Maximumbooks)                                          //14        //5 + //6
                {
                    throw new InvalidOperationException($"Cannot borrow more than {employee.Maximumbooks} books");  //15
                }

                employee.BorrowedBooks.Add(bookTitle);                                                              //16
                employee.Borrowed = employee.BorrowedBooks.Count;                                                   //17
                Console.WriteLine($"{employee.Name} has successfully borrowed '{bookTitle}'");                      //18
                Console.WriteLine($"Total books borrowed: {employee.Borrowed}/{employee.Maximumbooks}");            //19
            }
            catch (Exception ex)                                                                                    //20
            {
                Console.WriteLine($"Error: {ex.Message}");                                                          //21
            }
        }

        public void Return(IList<Employee> employeelist, string ID, string bookTitle)
        {
            int ItemIndex = FindIndex(employeelist, ID);                                    //22
            var employee = employeelist[ItemIndex];                                         //23

            try                                                                             //24
            {
                if (string.IsNullOrWhiteSpace(bookTitle))                                   //25        //7 + //8
                {
                    throw new ArgumentException("Book title cannot be empty");              //26
                }

                if (!employee.BorrowedBooks.Contains(bookTitle))                            //27        //9 + //10
                {
                    throw new InvalidOperationException($"'{bookTitle}' not found in borrowed books");      //28
                }

                employee.BorrowedBooks.Remove(bookTitle);                                   //29
                employee.Borrowed = employee.BorrowedBooks.Count;                           //30

                // ADD THIS LINE - Show thank you message
                employee.ShowReturnThanks(bookTitle);                                       //31

                Console.WriteLine($"{employee.Name} has successfully returned '{bookTitle}'");              //32
                Console.WriteLine($"Total books borrowed: {employee.Borrowed}/{employee.Maximumbooks}");    //33
            }
            catch (Exception ex)                                                            //34
            {
                Console.WriteLine($"Error: {ex.Message}");                                  //35
            }
        }

        public void DisplayEmployees(IList<Employee> employeelist)                          
        {
            foreach (var employee in employeelist)                                          //36
            {
                Console.WriteLine($"{employee.Name}, ID: {employee.ID}, is an employee. Their salary is: {employee.Salary} and has a total of {employee.Borrowed} books borrowed"); //37
            }
        }


        public void ChangeSalary(IList<Employee> employeelist, string ID, int Change)
        {
            int ItemIndex = FindIndex(employeelist, ID);                                    //38
            int check = employeelist[ItemIndex].Salary + Change;                            //39

            if (check >= 0)                                                                 //40        //11
            {
                employeelist[ItemIndex].Salary += Change;                                   //41
                Console.WriteLine($"{employeelist[ItemIndex].Name}'s Salary has been changed. their new salary is: {employeelist[ItemIndex].Salary}");      //41
            }
            else                                                                                        //12
            {
                Console.WriteLine("This change whould cause the Salary to be negative.");                                                                   //42
                Console.WriteLine("The library is supposed to pay the employees, not the other way around.");                                               //43
            }
        }

    }
}

//employee statements: 43
//employee decisions: 12