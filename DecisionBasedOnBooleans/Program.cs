using System;

namespace DecisionBasedOnBooleans
{
    class Program
    {
        static void Main(string[] args)
        {
            bool lectureInteresting;
            bool friendJoins;
            bool hasAssignmentProblems;
            
            Console.Write("Is the lecture topic interesting? (y/n): ");
            lectureInteresting = ReadYesNo();

            Console.Write("Does one of your friends join? (y/n): ");
            friendJoins = ReadYesNo();

            Console.Write("Do you have problems with the assignment? (y/n): ");
            hasAssignmentProblems = ReadYesNo();
            
            var goToLecture = lectureInteresting && (friendJoins || hasAssignmentProblems);

            if (goToLecture)
                Console.WriteLine("Decision: Go to the lecture.");
            else
                Console.WriteLine("Decision: Stay at home.");
        }
        
        static bool ReadYesNo()
        {
            var answer = Console.ReadLine() ?? "";
            answer = answer.Trim().ToLower();

            return answer == "y" || answer == "yes";
        }
    }
}