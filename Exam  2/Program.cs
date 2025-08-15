using System;
using System.Collections.Generic;
using System.Diagnostics;

#region Answer Class
class Answer
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }

    public override string ToString() => $"{AnswerId}. {AnswerText}";
}
#endregion

#region Question Classes
abstract class Question
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Marks { get; set; }
    public Answer[] Answers { get; set; }
    public int CorrectAnswerId { get; set; }

    public abstract void ShowQuestion();
}

class MCQQuestion : Question
{
    public MCQQuestion(string header, string body, int marks, Answer[] answers, int correctId)
    {
        Header = header;
        Body = body;
        Marks = marks;
        Answers = answers;
        CorrectAnswerId = correctId;
    }

    public override void ShowQuestion()
    {
        Console.WriteLine(Header);
        Console.WriteLine(Body);
        foreach (var ans in Answers)
            Console.WriteLine(ans);
    }
}

class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, string body, int marks, int correctId)
    {
        Header = header;
        Body = body;
        Marks = marks;
        Answers = new Answer[]
        {
            new Answer{AnswerId=1, AnswerText="True"},
            new Answer{AnswerId=2, AnswerText="False"}
        };
        CorrectAnswerId = correctId;
    }

    public override void ShowQuestion()
    {
        Console.WriteLine(Header);
        Console.WriteLine(Body);
        foreach (var ans in Answers)
            Console.WriteLine(ans);
    }
}
#endregion

#region Exam Classes
abstract class Exam
{
    public int Time { get; set; }
    public List<Question> Questions { get; set; }
    public abstract void ShowExam();
}

class FinalExam : Exam
{
    public override void ShowExam()
    {
        int totalScore = 0, userScore = 0;
        Stopwatch sw = Stopwatch.StartNew();

        foreach (var q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your answer: ");
            int ans = int.Parse(Console.ReadLine());

            totalScore += q.Marks;
            if (ans == q.CorrectAnswerId) userScore += q.Marks;

            Console.WriteLine();
        }

        sw.Stop();
        Console.WriteLine($"Your score: {userScore}/{totalScore}");
        Console.WriteLine($"Time taken: {sw.Elapsed.Minutes}m {sw.Elapsed.Seconds}s");
    }
}

class PracticalExam : Exam
{
    public override void ShowExam()
    {
        int totalScore = 0, userScore = 0;
        Stopwatch sw = Stopwatch.StartNew();

        foreach (var q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your answer: ");
            int ans = int.Parse(Console.ReadLine());

            totalScore += q.Marks;
            if (ans == q.CorrectAnswerId) userScore += q.Marks;

            Console.WriteLine($"Correct answer: {q.CorrectAnswerId}");
            Console.WriteLine();
        }

        sw.Stop();
        Console.WriteLine($"Your score: {userScore}/{totalScore}");
        Console.WriteLine($"Time taken: {sw.Elapsed.Minutes}m {sw.Elapsed.Seconds}s");
    }
}
#endregion

#region Subject Class
class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam Exam { get; set; }

    public void CreateExam()
    {
        Console.WriteLine($"Creating Exam for {SubjectName}");
    }
}
#endregion

#region Main Program
class Program
{
    static void Main()
    {
        Console.WriteLine("Type of exam (1: Practical, 2: Final): ");
        int type = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter exam time (30-180): ");
        int time = int.Parse(Console.ReadLine());
        if (time < 30 || time > 180) { Console.WriteLine("Invalid time"); return; }

        Console.WriteLine("Enter number of questions: ");
        int numQ = int.Parse(Console.ReadLine());

        List<Question> questions = new List<Question>();

        for (int i = 0; i < numQ; i++)
        {
            Console.WriteLine($"Question {i + 1} Type (1: MCQ, 2: True/False): ");
            int qType = int.Parse(Console.ReadLine());

            Console.Write("Enter question header: ");
            string header = Console.ReadLine();

            Console.Write("Enter question body: ");
            string body = Console.ReadLine();

            Console.Write("Enter marks: ");
            int marks = int.Parse(Console.ReadLine());

            if (qType == 1)
            {
                Answer[] answers = new Answer[3];
                for (int a = 0; a < 3; a++)
                {
                    Console.Write($"Enter choice {a + 1}: ");
                    answers[a] = new Answer { AnswerId = a + 1, AnswerText = Console.ReadLine() };
                }
                Console.Write("Enter correct answer number: ");
                int correct = int.Parse(Console.ReadLine());
                questions.Add(new MCQQuestion(header, body, marks, answers, correct));
            }
            else
            {
                Console.Write("Enter correct answer (1: True, 2: False): ");
                int correct = int.Parse(Console.ReadLine());
                questions.Add(new TrueFalseQuestion(header, body, marks, correct));
            }
        }

        Exam exam;
        if (type == 1) exam = new PracticalExam();
        else exam = new FinalExam();

        exam.Time = time;
        exam.Questions = questions;

        Subject subject = new Subject { SubjectId = 1, SubjectName = "Programming", Exam = exam };

        Console.Write("Start exam? (Y/N): ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            exam.ShowExam();
        }
    }
}
#endregion
