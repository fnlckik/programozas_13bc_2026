
namespace Penzvaltas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> bill = [5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000, 10000, 20000];
            int total = 69420; // 20000 20000 20000 5000 2000 2000 200 200 20

            //bill = [1, 2, 5];
            //total = 7;

            // Gond: mohó választás nem megoldhatóra vezet
            //bill = [3, 5];
            //total = 12;

            bill = [1, 3, 4];
            total = 6;

            //Change(bill, total);
            Greedy(bill, total);
        }

        // Mohó: használjuk a legnagyobb címletet amíg csak lehet
        // Csak akkor működik, ha bármelyik címlet legalább kétszer akkora, mint az utána következő.
        // O(n*log(n) + total) == maradékos osztás => O(n*log(n) + n) = O(n*log(n))
        private static void Greedy(List<int> bill, int total)
        {
            bill = bill.OrderByDescending(e => e).ToList();
            int i = 0; // aktuálisan használt címlet
            while (total > 0)
            {
                if (bill[i] <= total) // tudok fizetni vele?
                {
                    Console.Write(bill[i] + " ");
                    total -= bill[i];
                }
                else i++;
            }
        }

        // O(n*total)
        private static void Change(List<int> bill, int total)
        {
            int n = bill.Count;
            int[,] opt = new int[n + 1, total + 1];

            opt[0, 0] = 0;

            // 1. oszlop
            for (int i = 1; i <= n; i++)
            {
                opt[i, 0] = 0;
            }

            // 1. sor
            for (int j = 1; j <= total; j++)
            {
                opt[0, j] = int.MaxValue; // + végtelen
            }

            // Táblázat feltöltése
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= total; j++)
                {
                    int choose = int.MaxValue; // nem megoldható probléma
                    if (j - bill[i-1] >= 0) // Ha ki tudom fizetni
                    {
                        choose = 1 + opt[i, j - bill[i-1]]; // új index: j - bill[i]
                    }
                    int discard = opt[i - 1, j];
                    opt[i, j] = Math.Min(choose, discard);
                }
            }

            //for (int i = 0; i <= n; i++)
            //{
            //    for (int j = 0; j <= total; j++)
            //    {
            //        Console.Write(opt[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            Console.WriteLine(opt[n, total]);

            int r = n;
            int c = total;
            while (r != 0)
            {
                if (opt[r, c] == opt[r-1, c])
                {
                    r--;
                }
                else
                {
                    Console.Write(bill[r - 1] + " ");
                    c -= bill[r - 1];
                }
            }
        }
    }
}
