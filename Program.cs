namespace verifica_v2
{
    internal class Program
    {
        static bool Binary_equal(int[,] matrix)
        {
            bool done = false;
            int[] sample = new int[matrix.GetLength(1)];
            int counter = 0, c = 0;
            while (done == false)
            {

                int[] searched = new int[matrix.GetLength(1)];
                counter = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sample[j] = matrix[c, j];

                }
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    if (i == c)
                    {
                        i++;
                        if (i == matrix.GetLength(0))
                        {
                            done = true;
                        }
                    }
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        sample[j] = matrix[i, j];
                    }
                    for (int a = 0; a < sample.Length; a++)
                    {
                        if (sample[a] == searched[a])
                        {
                            counter++;
                        }
                    }
                    if (counter == sample.Length)
                    {
                        return true;
                    }
                }
                c++;
            }
            return false;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
