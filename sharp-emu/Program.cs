namespace sharp_emu; 

class Program
{
    static void Main(string[] args)
    {
        for (int i = 0; i <= 255; i++)
        {
            Console.Write(
                $"case 0b{Convert.ToString(i, 2)}: {{}}\n"
            );
        }
    }
}