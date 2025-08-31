namespace OOPEXAM02
{
    using System;
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter Subject Name:");
            var SubjectName = Console.ReadLine();

            Console.Write("Enter Exam Type (1-Practical, 2-Final):");
            int ExamType = int.Parse(Console.ReadLine() ?? "1");

            Console.Write("Enter Exam Time:");
            int ExamTime = int.Parse(Console.ReadLine() ?? "60");

            Subject subject = new Subject(1, SubjectName );
            Exam exam = (ExamType == 1) ? new FinalExam(ExamTime) : new PracticalExam(ExamTime);

            Console.Write("Enter Number of Questions:");
            int numQuestions = int.Parse(Console.ReadLine() ?? "1");

            for (int i = 1; i <= numQuestions; i++)
            {
                Console.WriteLine($"----Add Question {i}----");
                Console.Write("Enter Question Type (1-True/False, 2-MCQ):");
                int questionType = int.Parse(Console.ReadLine() ?? "1");
                Console.Write("Enter Question Body:");
                string questionBody = Console.ReadLine();

                Console.Write("Enter Question Mark:");
                int questionMark = int.Parse(Console.ReadLine() ?? "5");
                if (questionType == 1)
                {
                    Console.Write("Right Answer (1-True, 2-False):");
                    int rightAnswer = int.Parse(Console.ReadLine() ?? "1");
                    var question = new TrueFalseQuestion($"Q{i}", questionBody, questionMark, new Answer(rightAnswer, rightAnswer == 1 ? "True" : "False"));

                    exam.Questions.Add(question);
                }
                else 
                { 
                    var answers = new List<Answer>();
                    for (int j = 1; j <= 4; j++)
                    {
                        Console.Write($"Enter Answer {j} :");
                        answers.Add(new Answer(j, Console.ReadLine()));
                    }
                    Console.Write("Right Answer (1-4):");
                    int rightAnswer = int.Parse(Console.ReadLine() ?? "1");
                    var question = new MCQQuestion($"Q{i}", questionBody, questionMark, answers, answers.Find(a => a.Id == rightAnswer));
                    exam.Questions.Add(question);

                }
            }
            subject.AssignExam(exam);
           
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Student Mode ");
            subject.StartExam();

        }
        
           
    }
}