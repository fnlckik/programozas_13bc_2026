namespace Graph
{
    public class GraphD
    {
        private int n;
        private List<List<int>> nodes;

        public GraphD(int n)
        {
            this.n = n;
            nodes = [];
            for (int i = 0; i < n; i++)
            {
                nodes.Add([]);
            }
        }

        public void AddEdge(int p, int q)
        {
            nodes[p - 1].Add(q - 1);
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
