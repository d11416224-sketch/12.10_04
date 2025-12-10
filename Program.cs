namespace _12._10_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = { 98, 75, 56, 88, 67 };

            string[] names = new string[5] { "A", "B", "C", "D", "E" };

            names[0] = "陳會安";
            names[1] = "江小魚";
            names[2] = "陳允傑";
            names[3] = "楊過";
            names[4] = "小龍女";

            string myName = names[2];
            int myGrade = grades[2];

            //Console.WriteLine(myName);
            //Console.WriteLine(myGrade);

            int sum = 0;
            foreach (int element in grades)
            {
                Console.WriteLine(element);
                sum += element;
            }
            Console.WriteLine(sum);
        }
    }
}
