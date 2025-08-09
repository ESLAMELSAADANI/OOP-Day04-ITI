using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab
{
    internal class Employee
    {

        #region Fields

        int id;
        string name;
        int age;
        decimal salary;

        #endregion

        #region Constructors

        public Employee(int _id, string _name)
        {
            id = _id;
            name = _name;
            age = 30;
            salary = 6000;
        }
        public Employee(int _id, string _name, int _age)
        {
            id = _id;
            name = _name;
            SetAge(_age);
            salary = 6000;
        }
        public Employee(int _id, string _name, int _age, decimal _salary)
        {
            id = _id;
            name = _name;
            SetAge(_age);
            salary = _salary;
        }

        #endregion

        #region Methods

        //Setters
        public void SetId(int _id)
        {
            id = _id;
        }
        public void SetName(string Name)
        {
            name = Name;
        }
        public void SetAge(int _age)
        {
            if (_age > 20)
                age = _age;
            else
                Console.WriteLine("Invalid Age!");
        }
        public void SetSalary(int _salary)
        {
            salary = _salary;
        }

        //Getters
        public int GetId()
        {
            return id;
        }
        public string GetName()
        {
            return name;
        }
        public int GetAge()
        {
            return age;
        }
        public decimal GetSalary()
        {
            return salary;
        }

        //Print
        public void Print()
        {
            Console.WriteLine($"id = {id} - name = {name} - age = {age} - salary = {salary}");
            Console.WriteLine();
        }

        #endregion

    }
}
