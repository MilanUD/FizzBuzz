using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isStringValid = false;
            string sentence = string.Empty;
            while (!isStringValid) {
                Console.WriteLine("Input a string between 7 and 100 characters");
                sentence = Console.ReadLine();
                if (sentence != null && sentence.Length>=7 && sentence.Length<=100)
                {
                    isStringValid = true;
                }
            }

            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzDetector solution = detector.getOverlappings(sentence);
            Console.WriteLine(solution.FizzBuzzString);
            Console.WriteLine(solution.FizzBuzzCount);

            Console.WriteLine("Unit test 1");
            string sentenceUnitTest1 = "One two three four five";
            FizzBuzzDetector solutionUnitTest1 = detector.getOverlappings(sentenceUnitTest1);
            Console.WriteLine(solutionUnitTest1.FizzBuzzString);
            Console.WriteLine(solutionUnitTest1.FizzBuzzCount);
            if (solutionUnitTest1.FizzBuzzCount == 2 && solutionUnitTest1.FizzBuzzString == " One two Fizz four Buzz")
            {
                Console.WriteLine("Unit test 1 success");
            }

            Console.WriteLine("Unit test 2");
            string sentenceUnitTest2 = "I've been in love with you for as long as I can remember, these feelings I have cannot stop.";
            FizzBuzzDetector solutionUnitTest2 = detector.getOverlappings(sentenceUnitTest2);
            Console.WriteLine(solutionUnitTest2.FizzBuzzString);
            Console.WriteLine(solutionUnitTest2.FizzBuzzCount);
            if (solutionUnitTest2.FizzBuzzCount == 8 && solutionUnitTest2.FizzBuzzString == " I've been Fizz love Buzz Fizz for as Fizz Buzz I Fizz remember these FizzBuzz I have Fizz stop")
            {
                Console.WriteLine("Unit test 2 success");
            }

            Console.WriteLine("Unit test 3");
            string sentenceUnitTest3 = "I love pokemon";
            FizzBuzzDetector solutionUnitTest3 = detector.getOverlappings(sentenceUnitTest3);
            Console.WriteLine(solutionUnitTest3.FizzBuzzString);
            Console.WriteLine(solutionUnitTest3.FizzBuzzCount);
            if (solutionUnitTest3.FizzBuzzCount == 1 && solutionUnitTest3.FizzBuzzString == " I love Fizz")
            {
                Console.WriteLine("Unit test 3 success");
            }

            Console.WriteLine("Unit test 4");
            string sentenceUnitTest4 = "Hello world";
            FizzBuzzDetector solutionUnitTest4 = detector.getOverlappings(sentenceUnitTest4);
            Console.WriteLine(solutionUnitTest4.FizzBuzzString);
            Console.WriteLine(solutionUnitTest4.FizzBuzzCount);
            if (solutionUnitTest4.FizzBuzzCount == 0 && solutionUnitTest4.FizzBuzzString == " Hello world")
            {
                Console.WriteLine("Unit test 4 success");
            }

            Console.WriteLine("Unit test 5");
            string sentenceUnitTest5 = "If I ever were to lose you, I would surely lose myself";
            FizzBuzzDetector solutionUnitTest5 = detector.getOverlappings(sentenceUnitTest5);
            Console.WriteLine(solutionUnitTest5.FizzBuzzString);
            Console.WriteLine(solutionUnitTest5.FizzBuzzCount);
            if (solutionUnitTest5.FizzBuzzCount == 6 && solutionUnitTest5.FizzBuzzString == " If I Fizz were Buzz Fizz you I Fizz Buzz lose Fizz")
            {
                Console.WriteLine("Unit test 5 success");
            }

        }
    }
}
