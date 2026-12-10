namespace Graph
{
    // Irányítatlan, súlyozatlan (u = undirected, u = unweight)


    public class Graph
    {
        private int n; // csúcsok száma
        private bool[,] matrix; // matrix[i, j]: i+1. és j+1. csúcsok között van-e él?

        public Graph(int n)
        {
            this.n = n;
            this.matrix = new bool[n, n];
        }

        // Eltárolja (p, q) élt. p=1..n, q=1..n
        public void AddEdge(int p, int q)
        {
            matrix[p-1, q-1] = true;
            matrix[q-1, p-1] = true;
        }

        public override string ToString()
        {
            string result = "graph G {\n    ";
            for (int i = 1; i <= n; i++)
            {
                result += $"{i} ";
            }
            result += "\n";
            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)
                {
                    if (matrix[i, j])
                    {
                        result += $"    {i + 1} -- {j + 1}\n";
                    }
                }
            }
            result += "}";
            return result;
        }
    }
}
