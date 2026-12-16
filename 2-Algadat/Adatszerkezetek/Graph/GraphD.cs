namespace Graph
{
    // directed (irányított)
    internal class GraphDA : IGraph
    {
        private int n;
        private bool[,] matrix; // matrix[i, j]: i+1. csúcsból j+1. csúcsba van-e él?

        public GraphDA(int n)
        {
            Resize(n);
        }

        public void Resize(int n)
        {
            this.n = n;
            this.matrix = new bool[n, n];
        }

        // Eltárolja (p, q) élt. p=1..n, q=1..n
        public void AddEdge(int p, int q)
        {
            matrix[p - 1, q - 1] = true;
        }

        // Van-e (p, q) él? => O(1)
        public bool HasEdge(int p, int q)
        {
            return matrix[p - 1, q - 1];
        }

        // Mennyi a "p" csúcs fokszáma? => O(n)
        public int Degree(int p)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (matrix[p - 1, j])
                {
                    count++;
                }
            }
            //if (matrix[p - 1, p - 1]) count++;
            return count;
        }

        // A "p" csúcs "i". szomszédját adja meg. => O(n)
        public int GetNeighbor(int p, int i)
        {
            if (i <= 0) throw new ArgumentOutOfRangeException("A szomszés sorszáma csak pozitív lehet.");
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (matrix[p - 1, j]) count++;
                if (count == i) return j + 1;
            }
            throw new ArgumentException($"A csúcsból csak {count} él húzható.");
        }

        public override string ToString()
        {
            string result = "digraph G {\n    ";
            for (int i = 1; i <= n; i++)
            {
                result += $"{i} ";
            }
            result += "\n";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j])
                    {
                        result += $"    {i + 1} -> {j + 1}\n";
                    }
                }
            }
            result += "}";
            return result;
        }
    }
}
