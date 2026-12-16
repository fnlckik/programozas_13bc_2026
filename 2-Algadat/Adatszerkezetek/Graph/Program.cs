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

            GraphA g1 = new(0);
            ReadGraph(g1, "../../../Data/g1.txt");
            Console.WriteLine(g1);
            Console.WriteLine("Van-e (1, 2) él? " + g1.HasEdge(1, 2));
            Console.WriteLine("Van-e (1, 3) él? " + g1.HasEdge(1, 3));
            Console.WriteLine("A 2-es csúcs fokszáma: " + g1.Degree(2));
            Console.WriteLine("A 2. csúcs 4. szomszédja: " + g1.GetNeighbor(2, 4));
            //Console.WriteLine("A 2. csúcs 5. szomszédja: " + g1.GetNeighbor(2, 5));
            //Console.Clear();

            //GraphB g1b = new(6);
            //g1b.AddEdge(1, 2);
            //g1b.AddEdge(1, 4);
            //g1b.AddEdge(2, 3);
            //Console.WriteLine(g1b);
            GraphB g1b = new(0);
            ReadGraph(g1b, "../../../Data/g1.txt");
            Console.WriteLine(g1b);
            Console.WriteLine("Van-e (1, 2) él? " + g1b.HasEdge(1, 2));
            Console.WriteLine("Van-e (1, 3) él? " + g1b.HasEdge(1, 3));
            Console.WriteLine("A 2-es csúcs fokszáma: " + g1b.Degree(2));
            Console.WriteLine("A 2. csúcs 4. szomszédja: " + g1b.GetNeighbor(2, 4));
            Console.Clear();

            // Irányított gráfok
            GraphDA g2 = new(0);
            ReadGraph(g2, "../../../Data/g2.txt");
            Console.WriteLine(g2);
        }

        static void ReadGraph<Graph>(Graph g, string path) where Graph : IGraph
        {
            using StreamReader sr = new(path);
            int n = int.Parse(sr.ReadLine()!);
            g.Resize(n);
            while (!sr.EndOfStream)
            {
                string[] temp = sr.ReadLine()!.Split(" ");
                int p = int.Parse(temp[0]);
                int q = int.Parse(temp[1]);
                g.AddEdge(p, q);
            }
        }
    }
}
