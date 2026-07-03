namespace SinavNotuHesaplama;

public static class LetterGrade
{
  public static void FindLetterGrade(double grade, string className)
  {
    if (grade > 100)
    {
      throw new Exception("Grade cannot be above 100");
    }
    if (grade >= 90)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is AA. Your status is PASSED.");
    }
    else if (grade >= 85)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is BA. Your status is PASSED.");
    }
    else if (grade >= 80)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is BB. Your status is PASSED.");
    }
    else if (grade >= 75)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is CB. Your status is PASSED.");
    }
    else if (grade >= 65)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is CC. Your status is PASSED.");
    }
    else if (grade >= 60)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is DC. Your status is PASSED.");
    }
    else if (grade >= 55)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is DD. Your status is PASSED.");
    }
    else if (grade >= 50)
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is FD. Your status is FAILED.");
    }
    else
    {
      Console.WriteLine($"Result: Your grade point average for the {className} course is {grade}. Your letter grade is FF. Your status is FAILED.");
    }
  }
}