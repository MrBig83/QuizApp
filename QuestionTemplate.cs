using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizApp
{
    public class QuestionTemplate
    {
        
        public string QuestionText { get; set; }
        public string Alt1 { get; set; }
        public string Alt2 { get; set; }
        public string Alt3 { get; set; }
        public string Alt4 { get; set; }
        public string CorrectAnswer { get; set; }

        //Konstruktor
        public QuestionTemplate(string questionText, string alt1, string alt2, string alt3, string alt4, string correctAnswer)
        {
            QuestionText = questionText;
            Alt1 = alt1;
            Alt2 = alt2;
            Alt3 = alt3;
            Alt4 = alt4;
            CorrectAnswer = correctAnswer;
        }

        //Metod för att visa frågan och alternativen
        public void DisplayQuestion()
        {
            Console.WriteLine();
            Console.WriteLine(QuestionText);
            Console.WriteLine(Alt1);
            Console.WriteLine(Alt2);
            Console.WriteLine(Alt3);
            Console.WriteLine(Alt4);
            Console.WriteLine();
            Console.WriteLine("Ange ditt svar (A, B, D eller D): ");
            Console.WriteLine();


        }


        //Metod för att ta hand om svaret
        public bool CheckAnswer(string userAnswer)
        {
            switch (userAnswer)
            {
                case "A" when CorrectAnswer == "A":
                case "B" when CorrectAnswer == "B":
                case "C" when CorrectAnswer == "C":
                case "D" when CorrectAnswer == "D":
                    Console.Clear();

                    Console.WriteLine("Korrekt!");
                    //points++;
                    //Console.WriteLine($"Du har {points} poäng.");
                    return true;

                default:
                    Console.Clear();

                    Console.WriteLine($"Fel svar. Det korrekta svaret är {CorrectAnswer}");
                    //Console.WriteLine($"Du har {points} poäng.");

                    return false; 
                    
            }
        }

    }
}
