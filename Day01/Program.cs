using Day00;

namespace Day01{
    internal class Program : Base{
        public static void Main(string[] args){
            new Program();
        }

        override protected long SolveOne(){
            var input = ReadFileToArray(PathOne);
            var dict = new Dictionary<string, int>();
            foreach (var s in input)
            {
                if (!dict.TryAdd(s, 1))
                {
                    dict[s]++;
                }
            }

            var topThree = dict.Values.OrderDescending().Take(3).ToList();
            var topThreeKeys = dict.Where(kvp => topThree.Contains(kvp.Value))
                .Select(kvp => int.Parse(kvp.Key))
                .ToList();
            var result = topThreeKeys.Aggregate(1, (acc, val) => acc * val);

          

            return result;
        }

        override protected long SolveTwo(){
            var input = ReadFileToArray(PathOne);
            var dict = new Dictionary<string, int>();
            foreach (var s in input)
            {
                if (!dict.TryAdd(s, 1))
                {
                    dict[s]++;
                }
            }

            var topThree = dict.Values.Order().Take(3).ToList();
            var topThreeKeys = dict.Where(kvp => topThree.Contains(kvp.Value))
                .Select(kvp => int.Parse(kvp.Key))
                .ToList();
            var result = topThreeKeys.Aggregate(1, (acc, val) => acc * val);

          

            return result;
        }
    }
}