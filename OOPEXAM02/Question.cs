using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM02
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }

        public List<Answer> Answers { get; set; }

        public Answer RightAnswer { get; set; }

        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new List<Answer>();
        }

        public abstract void Show();

        public bool checkAnswer(int StudentChoice)
        {
            return Answers[StudentChoice - 1].Id == RightAnswer.Id;
        }

       
      
    }

    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark , Answer right) : base(header, body, mark)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
            RightAnswer = right;
        }
        public override void Show()
        {
            Console.WriteLine($"{Header}\n{Body} Mark: {Mark}");
            foreach (var answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }
    }
    public class MCQQuestion : Question 
    {
        public MCQQuestion(string header, string body, int mark, List<Answer> anwers, Answer right) : base(header, body, mark)
        {
            Answers.AddRange(anwers);
            RightAnswer = right;
        }
        public override void Show()
        {
            Console.WriteLine($"{Header}\n{Body} Mark: {Mark}");
            foreach (var answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }
        
    }

}
