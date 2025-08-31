using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM02
{
    public abstract class Exam
    {
        public int Time { get; set; }

        public List<Question> Questions { get; set; }

        protected Exam(int time)
        {
            Time = time;
            Questions = new List<Question>();
        }
        public abstract void ShowExam();
        public abstract void TakeExam();
    }

    public class PracticalExam : Exam
    {
        public PracticalExam(int time) : base(time)
        {
        }
        
        public override void ShowExam()
        {
            Console.WriteLine("------ Practical Exam ------");
        }

        public override void TakeExam()
        {
           int score = 0;
            foreach (var Q in Questions)
            {
                Q.Show();
                Console.Write("Your Answer : ");
                int Choice = int.Parse(Console.ReadLine() ?? "0");

                if (Q.checkAnswer(Choice))
                {
                    score += Q.Mark;
                }
                Console.WriteLine($"Correct Answer : {Q.RightAnswer.Text}\n");
                Console.WriteLine($"Your Total Score is : {score}");
            }
        }

    }

    public class FinalExam : Exam
    {
        public FinalExam(int time) : base(time)
        {
        }
        public override void ShowExam()
        {
            Console.WriteLine("------ Final Exam ------");

        }

        public override void TakeExam()
        {
            int score = 0;
            foreach (var Q in Questions)
            {
                Q.Show();
                Console.Write("Your Answer : ");
                int Choice = int.Parse(Console.ReadLine() ?? "0");
                if (Q.checkAnswer(Choice))
                {
                    score += Q.Mark;
                }
                Console.WriteLine($"Your Final Graed is : {score}");
            }


        }
    }

}
