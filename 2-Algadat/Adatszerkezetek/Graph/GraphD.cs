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

        public void AddEdge(int p, int q, int w = 0)
        {
            matrix[p - 1, q - 1] = true;
        }

        public bool HasEdge(int p, int q)
        {
            return matrix[p - 1, q - 1];
        }

        // O(n) => O(V)
        public int DegreeOut(int p)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (matrix[p - 1, j])
                {
                    count++;
                }
            }
            return count;
        }

        // O(V)
        public int DegreeIn(int p)
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, p-1])
                {
                    count++;
                }
            }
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

    internal class GraphDB : IGraph
    {
        private int n; // csúcsok száma
        private List<List<int>> nodes;

        public GraphDB(int n)
        {
            Resize(n);
        }

        public void Resize(int n)
        {
            this.n = n;
            nodes = [];
            for (int i = 0; i < n; i++)
            {
                nodes.Add([]); // row
            }
        }

        public void AddEdge(int p, int q, int w = 0)
        {
            nodes[p - 1].Add(q - 1);
        }

        public bool HasEdge(int p, int q)
        {
            return nodes[p - 1].Contains(q - 1);
        }

        // O(1)
        public int DegreeOut(int p)
        {
            return nodes[p - 1].Count;
        }

        // V: vertex, E: edge
        // O(V + E)
        public int DegreeIn(int p)
        {
            return nodes.Count(node => node.Contains(p - 1));
        }

        public int GetNeighbor(int p, int i)
        {
            return nodes[p - 1][i - 1] + 1;
        }

        public override string ToString()
        {
            string s = "digraph G {\n    ";
            for (int i = 1; i <= n; i++)
            {
                s += i + " ";
            }
            s += "\n";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < nodes[i].Count; j++)
                {
                    s += $"    {i + 1} -> {nodes[i][j] + 1}\n";
                }
            }
            s += "}";
            return s;
        }
    }
}
