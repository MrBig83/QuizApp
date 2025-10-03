using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace QuizApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till QuizWorld!");

            int points = 0;

            QuestionTemplate question1 = new QuestionTemplate("Vad heter huvudstaden i Frankrike?", "A) Berlin", "B) Stockholm", "C) Paris", "D) Oslo", "C");
            QuestionTemplate question2 = new QuestionTemplate("Vad heter huvudstaden i Norge?", "A) Berlin", "B) Stockholm", "C) Paris", "D) Oslo", "D");
            QuestionTemplate question3 = new QuestionTemplate("Vad heter huvudstaden i Sverige?", "A) Berlin", "B) Stockholm", "C) Paris", "D) Oslo", "B");
            QuestionTemplate question4 = new QuestionTemplate("Vad heter huvudstaden i Tyskland?", "A) Berlin", "B) Stockholm", "C) Paris", "D) Oslo", "A");

            question1.DisplayQuestion();
            string answer1 = Console.ReadLine().ToUpper();
            question1.CheckAnswer(answer1);
            if (question1.CheckAnswer(answer1)) points++;
            

            question2.DisplayQuestion();
            string answer2 = Console.ReadLine().ToUpper();
            question2.CheckAnswer(answer2);
            if (question2.CheckAnswer(answer2)) points++;

            question3.DisplayQuestion();
            string answer3 = Console.ReadLine().ToUpper();
            question3.CheckAnswer(answer3);
            if (question3.CheckAnswer(answer3)) points++;

            question4.DisplayQuestion();
            string answer4 = Console.ReadLine().ToUpper();
            question4.CheckAnswer(answer4);
            if (question4.CheckAnswer(answer4)) points++;

            Console.WriteLine($"Du fick {points} poäng!");
        }
    }
}

