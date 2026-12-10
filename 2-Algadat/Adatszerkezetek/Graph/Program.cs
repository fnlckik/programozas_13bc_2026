namespace Graph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Graph g = new(6);
            g.AddEdge(1, 2);
            g.AddEdge(1, 3);
            g.AddEdge(2, 5);
            Console.WriteLine(g);
        }
    }
}
