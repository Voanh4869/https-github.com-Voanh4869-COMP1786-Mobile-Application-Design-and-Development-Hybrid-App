using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CourseworkQuizApp
{
    public class Question
    {
        public enum QuestionType
        {
            MultipleChoice,
            TrueFalse,
            ShortAnswer
        }

        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public List<string> Options { get; set; } 
        public string CorrectAnswer { get; set; }  
        public string UserAnswer { get; set; }

        public List<string> AcceptableAnswers { get; set; }
        public bool IsCorrect { get; set; }

        public override string ToString() => Text;
    }
}
