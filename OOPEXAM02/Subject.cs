using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM02
{
    public class Subject
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
           
        }
        public void AssignExam(Exam exam)
        {
            Exam = exam;
        }
        public void StartExam()
        {
            Exam.ShowExam();
            Exam.TakeExam();
        }
    }
}
