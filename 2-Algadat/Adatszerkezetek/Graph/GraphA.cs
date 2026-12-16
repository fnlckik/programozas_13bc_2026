namespace Graph
{
    // Gráf ábrázolása (reprezentáció)
    // a) Szomszédsági mátrix (csúcsmátrix)
    // b) Szomszédsági lista (csúcslista)

    // Irányítatlan, súlyozatlan (u = undirected, u = unweight)
    // Tegyük fel, hogy a gráf egyszerű (nincs hurok, nincs többszörös él)

    // Csúcsmátrix
    public class GraphA
    {
        private int n; // csúcsok száma
        private bool[,] matrix; // matrix[i, j]: i+1. és j+1. csúcsok között van-e él?

        public GraphA(int n)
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
                if (matrix[p-1, j])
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

    // Csúcslista
    public class GraphB
    {
        private int n; // csúcsok száma
        private List<List<int>> nodes;

        public GraphB(int n)
        {
            this.n = n;
            nodes = [];
            for (int i = 0; i < n; i++)
            {
                nodes.Add([]); // row
            }
        }
    }
}
