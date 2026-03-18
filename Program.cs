namespace Command_Line
{
    class CommandLine
    {
        static void Main(String[] args)
        {
            int sum = 0;
            int n = int.Parse(args[0]);
            int max = n;
            int min = n;

            for(int i = 0; i<args.Length; i++)
            {
                int num = int.Parse(args[i]);
                sum = sum + num;
                if(num > max)
                {
                    max = num;
                }
                if (num > min)
                {
                    min = num;
                }
                int count = args.Length;
                double average = sum / count;
                Console.WriteLine("Sum = {0}", sum);
                Console.WriteLine("Max = {0}", max);
                Console.WriteLine("Min = {0}", min);
                Console.WriteLine("Count = {0}", count);
                Console.WriteLine("Average = {0}", average);
                Console.ReadLine();


            }
        }
    }
}
