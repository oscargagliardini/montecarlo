namespace montecarlo
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            int r = 100;
            int nlanci = 100000;
            int c = 0; int d=0;
            Console.WriteLine("Hello, World!");
            double maxx=10, maxy=10,area=0;
            area = maxx * maxy;
            Random rand = new Random();
            for(int i = 0; i < nlanci; i++) { 
            int x = rand.Next(10);
            int y = rand.Next(10);
            if (x < maxx/2)
            {
                c++;
            }
            else
            {
                d++;
            }
            }
            double areacerchio = 0;
            areacerchio = (r * r) * Math.PI;
            Console.WriteLine(c);
            Console.WriteLine(d);
        }
    }
}
