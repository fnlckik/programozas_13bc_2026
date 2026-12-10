namespace Graph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Graph g = new(6);
            //g.AddEdge(1, 2);
            //g.AddEdge(1, 3);
            //g.AddEdge(2, 5);
            //Console.WriteLine(g);

            Graph g1;
            using (StreamReader sr = new("../../../Data/g1.txt"))
            {
                int n = int.Parse(sr.ReadLine()!);
                g1 = new(n);
                while (!sr.EndOfStream)
                {
                    string[] temp = sr.ReadLine()!.Split(" ");
                    int p = int.Parse(temp[0]);
                    int q = int.Parse(temp[1]);
                    g1.AddEdge(p, q);
                }
            }
            Console.WriteLine(g1);
            Console.WriteLine("Van-e (1, 2) él? " + g1.HasEdge(1, 2));
            Console.WriteLine("Van-e (1, 3) él? " + g1.HasEdge(1, 3));
            Console.WriteLine("A 2-es csúcs fokszáma: " + g1.Degree(2));
            Console.WriteLine("A 2. csúcs 4. szomszédja: " + g1.GetNeighbor(2, 4));
            //Console.WriteLine("A 2. csúcs 5. szomszédja: " + g1.GetNeighbor(2, 5));
        }
    }
}
