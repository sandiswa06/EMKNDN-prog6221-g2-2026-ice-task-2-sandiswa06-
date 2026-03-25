using System.Media;

namespace sound_Integration
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // SoundPlayer wrongSound = new SoundPlayer("wrongSound.wav");
           // wrongSound.PlaySync();

            //Remeber the question is the key and answer is the value
            //for each question in the dictionary you will have to ask the question 
            //prompt for the answer

            //  Welcome the user with a title 
            Console.WriteLine("========================================");
            Console.WriteLine("   WELCOME TO THE GENERAL KNOWLEDGE Q/A!");
            Console.WriteLine("========================================");
            Console.WriteLine(); 

            
            Console.WriteLine("You will be asked a series of questions.");
            Console.WriteLine("Please answer each question with a single word.");
            Console.WriteLine("Let's begin!");
            Console.WriteLine("--------------------------");

            Dictionary<string, string> questionsAndAnswers = new Dictionary<string, string>()
            {
                { "What is the capital city of France?", "Paris" },
                { "Who wrote 'Romeo and Juliet'?", "Shakespeare" },
                { "What is the chemical symbol for water?", "H2O" },
                { "Which planet is known as the Red Planet?", "Mars" },
                { "What is the largest ocean on Earth?", "Pacific" }
               
            };

            //  Initialize SoundPlayer objects for sound effects ---
            SoundPlayer correctSound = new SoundPlayer("correctSound.wav");
            SoundPlayer wrongSound = new SoundPlayer("wrongSound.wav");
           

            //  Game variables 
            int score = 0;
            int totalQuestions = questionsAndAnswers.Count;
            string userAnswer;

            //  Loop through each question in the dictionary 
            foreach (KeyValuePair<string, string> item in questionsAndAnswers)
            {
                // Print the question 
                Console.WriteLine(item.Key);

                // Prompt the user for an answer
                Console.Write("Your answer: ");
                userAnswer = Console.ReadLine();

                //  Check the answer (case-insensitive, trim whitespace) 
                // The correct answer is item.Value
                if (userAnswer.Trim().Equals(item.Value, StringComparison.OrdinalIgnoreCase))
                {
                    
                    score++;
                    correctSound.PlaySync(); // Play the correct sound
                    Console.WriteLine("Correct!");
                }
                else
                {
                   
                    wrongSound.PlaySync(); // Play the wrong sound
                    Console.WriteLine($"Incorrect! The correct answer was: {item.Value}");
                }

                // Show the current score after each question
                Console.WriteLine($"Your current score: {score}/{totalQuestions}");
                Console.WriteLine("--------------------------");
            }

            //  End of game
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             END OF GAME");
            Console.WriteLine("========================================");
            Console.WriteLine($"Your final score is: {score} out of {totalQuestions}");

        }
    }
}
