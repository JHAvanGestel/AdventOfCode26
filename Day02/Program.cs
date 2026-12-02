using Day00;

namespace Day02{
    internal class Program : Base{
        public static void Main(string[] args){
            new Program();
        }

        override protected long SolveOne(){
            var input = ReadFileToArray(PathOne);
            WayPoint start = WayPoint.r;
            var totalDistance = 0;
            foreach (var c in input[0])
            {
                var destination = CharToEnum(c);
                var distance = Distance(start, destination);
                Console.WriteLine($"Distance from {start} to {destination} is {distance}");
                totalDistance += distance;
                start = destination;
            }

            return totalDistance;
        }

        public WayPoint CharToEnum(char c){
            return c switch{
                'r' => WayPoint.r,
                'o' => WayPoint.o,
                'y' => WayPoint.y,
                'g' => WayPoint.g,
                'b' => WayPoint.b,
                'v' => WayPoint.v,
                _ => throw new System.ArgumentException("Invalid character for WayPoint enum")
            };
        }

        public int Distance(WayPoint from, WayPoint to, bool loop = false){
            var numerOfWayPoints = Enum.GetValues(typeof(WayPoint)).Length;
            int fromIndex = (int)from;
            int toIndex = (int)to;
            int distance = toIndex - fromIndex;

            if (distance == 0) // we are doing a full loop to get back to the same point
                return loop ? 0 : numerOfWayPoints;

            if (distance > 0) //its positive we haven't looped yet
            {
                return distance;
            }

            //count until the end and add whatever we travel from the beginning of the loop
            var toEnd = numerOfWayPoints -
                        fromIndex; //if we are at the end (v = 5) we have to move to the beginning (r = 0) so we have to move 1 step
            var secondLoop =
                Distance(WayPoint.r, to, true); //we have to move from the beginning of the loop to the from point
            distance = toEnd + secondLoop;


            return distance;
        }


        override protected long SolveTwo(){
            var input = ReadFileToArray(PathOne);
            var dict = new Dictionary<char, int>();
            foreach (var c in input[0]) //convert to waypoints and calculate number of times a waypoint is instructed
            {
                WayPoint destination = CharToEnum(c);
                if (!dict.TryAdd(c, 1))
                {
                    dict[c]++;
                }
            }
            WayPoint start = WayPoint.r;
            var totalDistance = 0;
            var availableInstructions = dict.Where(kvp => kvp.Value > 0).Select(x=>x.Key).Select(CharToEnum).ToList();
            while (availableInstructions.Count>0)
            {
                var worst = Worst(start, availableInstructions);
                var distance = Distance(start, worst);
                totalDistance += distance;
                start = worst;
                dict[Enum.GetName(typeof(WayPoint), worst)![0]]--;
                availableInstructions = dict.Where(kvp => kvp.Value > 0).Select(x=>x.Key).Select(CharToEnum).ToList();


            }

            return totalDistance;
        }

        public WayPoint Worst(WayPoint start, List<WayPoint> availableInstructions){
            if(availableInstructions.Contains(start))
                return start;
            var worstDistance = 0;
            WayPoint? worst = null;
            availableInstructions.ForEach(x =>
            {
                var distance = Distance(start, x);
                if (distance > worstDistance)
                {
                    worstDistance = distance;
                    worst = x;
                }
            });
            return worst ?? throw new System.Exception("No worst waypoint found");
            
        }
    }

    
    public enum WayPoint{
        r,
        o,
        y,
        g,
        b,
        v
    }
}