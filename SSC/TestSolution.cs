using System.Diagnostics;
using System.Text;

namespace SSC
{
    public static class TestSolution
    {

        #region  Usage
        public static void TestSolutionSimple(string input = "abc")
        {
            var encodingResult = Solution.Encode(input);

            Console.WriteLine("input: " + input);
            Console.WriteLine("result: " + encodingResult);
        }

        public static void TestSolutionWithKeyboardInput()
        {
            Console.WriteLine("Please enter the text you want to encode:");
            var inputString = Console.ReadLine();
            var encodingResult = Solution.Encode(inputString!);

            Console.WriteLine("input: " + inputString);
            Console.WriteLine("result: " + encodingResult);
        }

        #endregion

        #region Stress Test
        public static void TestSolutionStress(int stressLevel = 100000)
        {

            var inputString = "wwwwaaadexxxxxx";

            var sw = Stopwatch.StartNew();

            for (int i = 0; i < stressLevel; i++)
            {
                Solution.Encode(inputString);
            }

            sw.Stop();

            Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        }

        #endregion

        #region InitialOwnTests
        public static int TestStringLoop(int stressLevel = 100000)
        {
            var sw = Stopwatch.StartNew();

            var encodingResult = "";

            for (int i = 0; i < stressLevel; i++)
            {
                encodingResult += i;
            }

            sw.Stop();

            Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");

            return stressLevel;
        }

        public static int TestStringBuilderLoop(int stressLevel = 100000)
        {
            var sw = Stopwatch.StartNew();

            var encodingResult = new StringBuilder();
            for (int i = 0; i < stressLevel; i++)
            {
                encodingResult.Append(i);
            }

            sw.Stop();

            Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");

            return stressLevel;
        }

        #endregion
    }
}