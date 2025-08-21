namespace Task_1
{
    internal class Program
    {
        static void PrintNumbers(List<int> Num)
        {
            if (Num.Count == 0)
            {
                Console.WriteLine("[] - the list is empty");
            }
            else
            {
                for (int i = 0; i < Num.Count; i++)
                {
                    Console.WriteLine($"[ {Num[i]} ]");
                }
            }
        }
        static void EnterNumbers(List<int> Num)
        {
            Console.Write("Enter a number to add =");
            int addedNumber = Convert.ToInt32(Console.ReadLine());
            Num.Add(addedNumber);
            Console.WriteLine($"{addedNumber} added.");
        }
        static void MeanValue(List<int> Num)
        {
            float Sum = 0;
            for (int i = 0; i < Num.Count; i++)
            {
                Sum = Sum + Num[i];
            }
            float Mean = Sum / Num.Count;
            Console.WriteLine($"The Mean Of The List = {Mean}");
        }
        static void SmallestNumber (List<int> Num)
        {
            int smallestnumber = Num[1];
            for (int i = 0; i < Num.Count; i++)
            {
                if (Num[i] <= smallestnumber)
                {
                    smallestnumber = Num[i];
                }
            }
            Console.WriteLine($"The Mean Of The List = {smallestnumber}");
        }
        static void LargestNumber (List<int> Num)
        {
            int largestnumber = Num[1];
            for (int i = 0; i < Num.Count; i++)
            {
                if (Num[i] >= largestnumber)
                {
                    largestnumber = Num [i];
                }
            }
            Console.WriteLine($"The Mean Of The List = {largestnumber}");
        }
        static void FindNumber(List<int> Num)
        {
            Console.Write("Please Enter The Number That u Want To Find =");
            int TaregetNumber = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < Num.Count; i++)
            {
                if (TaregetNumber == Num[i])
                {
                    Console.WriteLine($"The Target Number in index number : {i + 1}");
                }
                else
                {
                    Console.WriteLine($"The Target Number is not in the list");
                }
            }
        }
        static void ClearList(List<int> Num)
        {
            Num.Clear();
            Console.WriteLine("The List Is Cleared");
        }
        static void Main(string[] args)
        {
            List<int> Nums = new List<int>();
            bool flag = true;
            do
            {
                string letter;
                Console.WriteLine("P - Print Numbers");
                Console.WriteLine("A - Add a Number");
                Console.WriteLine("M - Display a Mean of Numbers");
                Console.WriteLine("S - Display The Smallest Numbers");
                Console.WriteLine("L - Display The Largest Numbers");
                Console.WriteLine("F - Find a Number");
                Console.WriteLine("C - Clear The List");
                Console.WriteLine("Q - Quit");

                Console.Write("Please Enter Your Option ==>");
                letter = Console.ReadLine().ToUpper();

                if (letter == "P")
                {
                   PrintNumbers(Nums);
                }
                if (letter == "A")
                {
                   EnterNumbers(Nums);
                }
                if (letter == "M")
                {
                   MeanValue(Nums);   
                }
                if (letter == "S")
                {
                   SmallestNumber(Nums);
                }
                if (letter == "L")
                {
                   LargestNumber(Nums);
                }
                if (letter == "F")
                {
                   FindNumber(Nums);
                }
                if (letter == "C")
                {
                    ClearList(Nums);
                }
                if (letter == "Q")
                {
                    flag = false;
                    Console.WriteLine("Quit the Application");
                }
            } while (flag != false);
        }
    }
}
