namespace Graph
{
    internal interface IGraph
    {
        void Resize(int n); // !important
        void AddEdge(int p, int q, int w); // !important
        bool HasEdge(int p, int q);
        //int Degree(int p);
        //int GetNeighbor(int p, int i);
    }
}
