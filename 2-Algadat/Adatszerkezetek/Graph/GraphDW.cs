namespace Graph
{
    // directed: irányított
    // weighted: súlyozott
    internal class GraphDWA : IGraph
    {
        private int n;
        private int[,] matrix; // matrix[i, j]: i+1. csúcsból a j+1. csúcsba futó él súlya

        public GraphDWA(int n)
        {
            Resize(n);
        }

        public void Resize(int n)
        {
            this.n = n;
            this.matrix = new int[n, n]; // fel lehetne tölteni végtelenekkel
        }

        public void AddEdge(int p, int q, int w)
        {
            matrix[p - 1, q - 1] = w;
        }

        // 0: nincs él (lehetne végtelen is)
        public bool HasEdge(int p, int q)
        {
            return matrix[p - 1, q - 1] != 0;
        }

        public int DegreeOut(int p)
        {
            int count = 0;
            for (int j = 1; j <= n; j++)
            {
                if (HasEdge(p, j))
                {
                    count++;
                }
            }
            return count;
        }

        public int DegreeIn(int p)
        {
            int count = 0;
            for (int i = 1; i <= n; i++)
            {
                if (HasEdge(i, p))
                {
                    count++;
                }
            }
            return count;
        }

        public int GetNeighbor(int p, int i)
        {
            if (i <= 0) throw new ArgumentOutOfRangeException("A szomszés sorszáma csak pozitív lehet.");
            int count = 0;
            for (int j = 1; j <= n; j++)
            {
                if (HasEdge(p, j)) count++;
                if (count == i) return j;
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
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (HasEdge(i, j))
                    {
                        result += $"    {i} -> {j} [label = {matrix[i-1, j-1]}]\n";
                    }
                }
            }
            result += "}";
            return result;
        }
    }

    internal class GraphDWB : IGraph
    {
        private int n; // csúcsok száma
        private List<List<Edge>> nodes; // nodes[i][j]: az i+1. csúcsból a j+1. csúcsba haladó ÉL

        public GraphDWB(int n)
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
            Edge e = new(q - 1, w);
            nodes[p - 1].Add(e);
        }

        // Van-e olyan éle a p-nek, ami q-ba mutat?
        public bool HasEdge(int p, int q)
        {
            return nodes[p - 1].Any(e => e.target == q-1);
        }

        public int DegreeOut(int p)
        {
            return nodes[p - 1].Count;
        }

        // Hány olyan csúcs van, amelynek van olyan éle, ami a p-be fut?
        public int DegreeIn(int p)
        {
            return nodes.Count(node => node.Any(e => e.target == p-1));
        }

        public int GetNeighbor(int p, int i)
        {
            return nodes[p - 1][i - 1].target + 1;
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
                    Edge e = nodes[i][j];
                    s += $"    {i + 1} -> {e.target + 1} [label = {e.weight}]\n";
                }
            }
            s += "}";
            return s;
        }
    }

    internal class Edge
    {
        public int target; // End, To
        public int weight;

        public Edge(int target, int weight)
        {
            this.target = target;
            this.weight = weight;
        }
    }
}
