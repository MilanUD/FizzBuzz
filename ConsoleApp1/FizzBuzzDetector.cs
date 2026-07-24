using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FizzBuzzDetector
    {
        public string FizzBuzzString {  get; set; }
        public int FizzBuzzCount { get; set; }

        public FizzBuzzDetector() {
            FizzBuzzCount = 0;
            FizzBuzzString = string.Empty;
        }

        public FizzBuzzDetector(string fizzBuzzString, int fizzBuzzCount)
        {
            FizzBuzzCount = fizzBuzzCount;
            FizzBuzzString = fizzBuzzString;
        }
        public FizzBuzzDetector getOverlappings(string inputString)
        {
            string[] words = inputString.Split(new char[] { ' ', ',', '.' }, StringSplitOptions.RemoveEmptyEntries);

            int fizzCounter = 0;
            int buzzCounter = 0;
            int fizzBuzzCounter = 0;

            int fizzBuzzCount = 0;

            string fizzBuzzString = string.Empty;

            foreach (string word in words)
            {

            }

            
            foreach (string word in words)
            {
                if (fizzBuzzCounter == 14)
                {
                    fizzBuzzString += " FizzBuzz";
                    fizzBuzzCount++;
                    fizzBuzzCounter = 0;
                    fizzCounter = 0;
                    buzzCounter = 0;

                }
                else if (fizzCounter == 2)
                {
                    fizzBuzzString += " Fizz";
                    fizzCounter = 0;
                    fizzBuzzCount++;
                    fizzBuzzCounter++;
                    buzzCounter++;

                }
                else if(buzzCounter == 4)
                {
                    fizzBuzzString += " Buzz";
                    buzzCounter = 0;
                    fizzBuzzCount++;
                    fizzBuzzCounter++;
                    fizzCounter++;


                }
                else
                {
                    buzzCounter++;
                    fizzCounter++;
                    fizzBuzzCounter++;
                    fizzBuzzString += " " + word;
                }
            } 
            return new FizzBuzzDetector(fizzBuzzString, fizzBuzzCount);
        }
    }
}
