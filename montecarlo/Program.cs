namespace modello_montecarlo_cerchio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Random = new Random();
            double distanza = 0, area;
            double xC = 10, yC = 5, r=3, a1=0, a2=0;

            Console.WriteLine("quanti lanci vuoi fare?");
            int lanci = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i <= lanci; i++)
            {
                Console.WriteLine();

                int random1 = Random.Next(21);
                int random2 = Random.Next(11);

                Console.WriteLine("x " + i + " è " + random1);
                Console.WriteLine("y " + i + " è " + random2);

                distanza = Math.Sqrt(((random1 - xC) * (random1 - xC)) + ((random2 - yC) * (random2 - yC)));

                if (distanza<=r)
                {
                    Console.WriteLine("DENTRO IL CERCHIO");
                    a1++;
                }

                else
                {
                    Console.WriteLine("FUORI DAL CERCHIO");
                    a2++;
                }

            }

            area = a1 / lanci;

            Console.WriteLine("l' area del cerchio è " + area);

            Console.WriteLine("i sassi fuori dal cerchio sono " + a2);
            Console.WriteLine("i sassi dentro al cerchio sono " + a1);

        }
    }

}
