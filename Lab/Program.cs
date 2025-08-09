
namespace Lab
{
    internal class Program
    {

        #region Make Array

        static int[] MakeArray(int size)
        {
            Console.WriteLine("Fill The Array => ");
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                Console.Write($"index {i} : ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            return arr;
        }

        #endregion

        #region Q01 - SWAP

        static void Swap(ref int num01, ref int num02)
        {
            int temp = num01;
            num01 = num02;
            num02 = temp;
        }

        #endregion

        #region Q02 - Func Accept Array As Parameter And Print It

        static void PrintArr(int[] arr)
        {
            arr[0] = 1000;
            for(int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
        }

        #endregion

        #region Q03 - Summ Elements Of Array

        static int SumArrElements(int[] arr)
        {
            int sum = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }

        #endregion

        static void Main(string[] args)
        {

            #region Q01 - SWAP

            //Console.WriteLine("===== SWAP =====");
            //int num01, num02;
            //Console.Write("Enter Num1: ");
            //num01 = int.Parse(Console.ReadLine());
            //Console.Write("Enter Num2: ");
            //num02 = int.Parse(Console.ReadLine());

            //Console.WriteLine($"Before Swap => num1 = {num01} - num2 = {num02}");

            //Swap(ref num01, ref num02);

            //Console.WriteLine($"After Swap => num1 = {num01} - num2 = {num02}");

            #endregion

            #region Q02 - Func Accept Array As Parameter And Print It

            //Console.Write("Enter Size Of Array: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = MakeArray(size);

            //PrintArr(arr);

            #endregion

            #region Q03 - Summ Elements Of Array

            //int[]arr = MakeArray(5);

            //int sum = SumArrElements(arr);

            //Console.WriteLine($"\nSummation Of Array Elements = {sum}");

            #endregion

            #region Q04 - Employee Class

            //Employee emp01 = new Employee(10, "Eslam");
            //emp01.Print();

            //Employee emp02 = new Employee(11, "Ahmed",20);
            //emp02.Print();

            //Employee emp03 = new Employee(12, "Khalid",50,9000);
            //emp03.Print();

            #endregion

            #region Q05 - Bank Account Class

            //BankAccount account01 = new BankAccount(10, "Eslam");
            //account01.Deposit(1000);
            //account01.Print();

            //account01.Withdraw(1500);

            //account01.Withdraw(999);
            //account01.Print();


            #endregion

            #region Q06 - Cpmplex Number Class

            //Complex c01 = new Complex(1, 5);
            //c01.Print();

            Complex c02 = new Complex(1, -2);
            c02.Print();

            Complex c03 = new Complex(1, 0);
            c03.Print();

            #endregion

        }


    }
}
