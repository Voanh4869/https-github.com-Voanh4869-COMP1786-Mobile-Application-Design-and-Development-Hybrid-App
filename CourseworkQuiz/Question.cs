using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseworkQuiz
{
    internal class Question
    {
        public enum QuestionType
        {
            MultipleChoice,
            TrueFalse,
            ShortAnswer
        }

        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public List<string> Options { get; set; }  // For Multiple Choice
        public string CorrectAnswer { get; set; }  // Always stored as string
    }
}