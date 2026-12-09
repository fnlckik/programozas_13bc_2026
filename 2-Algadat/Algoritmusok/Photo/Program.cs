namespace Photo
{
    public class Guest
    {
        public int arrival;
        public int departure;

        public Guest(int arrival, int departure)
        {
            this.arrival = arrival;
            this.departure = departure;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Mohó: lokális optimumot választjuk a globális optimum reményében
            // Mikor működik? Ha van olyan optimális megoldás, ami a mohó választással kezdődik.

            // Mohó választás: akkor fotózunk, ha muszáj (távozna olyan ember, aki még nincs képen)
            // Ötlet: rendezzünk távozás szerint növekvő sorrendbe

            // Biz:
            // Vegyünk egy olyan optimális megoldást, ami a mohó választásunkat nem tartalmazza.
            // Az első fotó korábban készült, mint a mohó választásunk. (különben az első ember nem lenne rajta)
            // Cseréljük ki ezt a mohó választásunkkal.
            // Ugyanannyi kép készül. Ugyanúgy mindenki rajta van egy fotón.
            // => Találtunk egy megoldást, ami a mohó választással kezdődik.

            List<Guest> guests = [];
            using StreamReader sr = new("../../../Forras/be2.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string[] temp = sr.ReadLine()!.Split(" ");
                int a = int.Parse(temp[0]);
                int d = int.Parse(temp[1]);
                Guest g = new(a, d);
                guests.Add(g);
            }

            guests = guests.OrderBy(g => g.departure).ToList();
            //Console.WriteLine(string.Join("\n", guests.Select(g => $"{g.arrival} {g.departure}")));

            List<int> chosen = [guests[0].departure-1];
            //int last = 0; // Utolsó fotó mikor készült?
            foreach (Guest g in guests)
            {
                if (g.arrival > chosen.Last()) // Muszáj: később érkezett, mint az utolsó fotó
                {
                    chosen.Add(g.departure - 1); // Távozása előtt fotózunk
                    //last = g.departure - 1;
                }
            }

            Console.WriteLine(chosen.Count);
            Console.WriteLine(string.Join(" ", chosen));
        }
    }
}
