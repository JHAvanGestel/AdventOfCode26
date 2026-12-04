using Day00;

namespace Day04
{
    internal class Program : Base
    {
        public static void Main(string[] args)
        {
            new Program();
        }

        override protected long SolveOne()
        {
            var input = ReadFileToArray(PathOne);
            long totalSize = 0;
            foreach (var barcode in input)
            {
                //calculate instruction
                string instruction = Instruction(barcode);
                totalSize += instruction.Length;
            }

            return totalSize;
        }

        public string Instruction(string barcode)
        {
            //determine the unique symbols in the barcode
            var uniqueSymbols = barcode.Distinct().Where(x => x != '?');
            //naive approach is to generate all permutations of the unique symbols (accounting for ? as a wildcard) and testing them all 
            string[] permutations = DeterminePermutations(barcode,uniqueSymbols);
            permutations = permutations.OrderBy(x => x.Length).ToArray(); //todo not sure we need this step
            
            foreach (var permutation in permutations)
            {
                if (Solve(barcode, permutation))
                    return permutation;
                
            }

            throw new Exception("No instruction found to solve the barcode");
        }

        private string[] DeterminePermutations(string barcode, IEnumerable<char> uniqueSymbols)
        {
            int maxLength = barcode.Length;
            throw new NotImplementedException();
        }

        private static bool Solve(string barcode, string permutation)
        {
            int i = 0;
            foreach (var c in barcode)
            {
                //get current permutation char based on index
                var permutationLetter = permutation[i];
                if (c != permutationLetter)
                    return false;
                // they match so we increment/reset i
                i = i == permutation.Length - 1 ? //if we are at the last letter
                    0 : //we start again in the front
                    i + 1; //otherwise we move to the next letter
            }

            return true;
        }


        override protected long SolveTwo()
        {
            throw new System.NotImplementedException();
        }
    }
}