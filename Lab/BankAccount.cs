using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab
{
    internal class BankAccount
    {

        #region Fields
        
        int id;
        string name;
        decimal balance;

        #endregion

        #region Constructors

        public BankAccount(int _id,string _name)
        {
            id = _id;
            name = _name;
            balance = 0;
        }

        #endregion

        #region Methods

        //Setters
        public void SetId(int _id)
        {
            id = _id;
        }
        public void SetName(int _name)
        {
            id = _name;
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

        //Deposit
        public void Deposit(int amount)
        {
            balance += amount;
        }

        //Withdraw
        public void Withdraw(int amount)
        {
            if (balance < amount)
                Console.WriteLine($"Amount entered exceeds account balance which is {balance:c} only\n");
            else
                balance -= amount;
        }

        //Print
        public void Print()
        {
            Console.WriteLine($"id = {id} - name = {name} - Balance = {balance:c}");
            Console.WriteLine();
        }

        #endregion

    }
}
