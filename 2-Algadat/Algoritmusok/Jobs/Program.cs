namespace Jobs
{
    public class Job
    {
        public int start;
        public int end;
        public int id;

        public Job(int start, int end, int id)
        {
            this.start = start;
            this.end = end;
            this.id = id;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Mohó választás: elsőnek azt a munkát vállaljuk, ami leghamarabb ér véget
            // Kéne: Van olyan optimális megoldás, ami a mohó választást tartalmazza.

            // Biz:
            // Vegyünk egy optimális megoldást.
            // I. Tartalmazza a mohó választást. ✅
            // II. Nem tartalmazza a mohó választást.
            // Minden munkája az optimális megoldásnak később ér véget (vagy ugyanakkor), mint a mohó választás.
            // Cseréljük meg az optimális megoldás első munkáját a mohó választással.
            // Munkák száma nem változik. A mohó választás a többi optimális munkát nem üti.

            // Cél: rendezzünk a munkák vége szerint növekvően
            List<Job> jobs = [];
            using StreamReader sr = new("../../../Forras/be2.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string[] temp = sr.ReadLine()!.Split(" ");
                int start = int.Parse(temp[0]);
                int end = int.Parse(temp[1]);
                Job job = new(start, end, jobs.Count+1);
                jobs.Add(job);
            }

            jobs = jobs.OrderBy(j => j.end).ToList();
            //Console.WriteLine(string.Join("\n", jobs.Select(j => $"{j.start} {j.end}")));

            List<int> chosen = [jobs[0].id];
            int free = jobs[0].end + 1; // ide tud először munkát vállalni
            for (int i = 1; i < jobs.Count; i++)
            {
                if (jobs[i].start >= free) // el tudjuk vállalni
                {
                    chosen.Add(jobs[i].id);
                    free = jobs[i].end + 1;
                }
            }

            Console.WriteLine(chosen.Count);
            Console.WriteLine(string.Join(" ", chosen));
        }
    }
}
