namespace StudentGrade
{
    internal class Program
    {
        #region GradeEnum
        //enum Grade
        //{
        //    A, B, C, D, F
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region StudentGrades

            /*
             Build a mini Student Grade Manager that combines all three topics.
                Requirements:
                Enum: Create a Grade enum with values: A, B, C, D, F.
                Array: Use an int[] array to store scores for 5 students.
                Functions: Write the following methods:
                  a) Method To GetGrade returns the grade enum based on score (A >= 90, B >= 80, C >= 70, D >= 60, F < 60).
                  b) Method To CalculateAverage returns the average of all scores.
                  c) Method To GetMinMax finds the min and max scores using out.
                The program should:
                Read 5 student scores from the user.
                Print each student's score and corresponding letter grade.
                Print the class average, minimum, and maximum scores.*/



            //int[] scores = new int[5];

            //for (int i = 0; i < scores.Length; i++)
            //{
            //    Console.Write($"Enter score for Student {i + 1}: ");
            //    scores[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("=========================");
            //Console.WriteLine("---- Report ----");

            //for (int i = 0; i < scores.Length; i++)
            //{
            //    Grade grade = GetGrade(scores[i]);
            //    Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {grade}");
            //}

            //// Class average
            //double avg = CalculateAverage(scores);

            //// Min & Max using out
            //GetMinMax(scores, out int minScore, out int maxScore);

            ////final results
            //Console.WriteLine("=========================");
            //Console.WriteLine($"Average: {avg}");
            //Console.WriteLine($"Highest Score: {maxScore}");
            //Console.WriteLine($"Lowest Score: {minScore}");

            //Console.ReadLine();
            #endregion
        }

        #region StudentGradesMethods

        //static Grade GetGrade(int score)
        //{
        //    if (score >= 90) return Grade.A;
        //    else if (score >= 80) return Grade.B;
        //    else if (score >= 70) return Grade.C;
        //    else if (score >= 60) return Grade.D;
        //    else return Grade.F;
        //}

        //static double CalculateAverage(int[] scores)
        //{
        //    int sum = 0;
        //    for (int i = 0; i < scores.Length; i++)
        //    {
        //        sum += scores[i];
        //    }
        //    return (double)sum / scores.Length;
        //}

        //static void GetMinMax(int[] scores, out int min, out int max)
        //{
        //    min = scores[0];
        //    max = scores[0];

        //    for (int i = 1; i < scores.Length; i++)
        //    {
        //        if (scores[i] < min) min = scores[i];
        //        if (scores[i] > max) max = scores[i];
        //    }
        //}
        #endregion
    }
}
