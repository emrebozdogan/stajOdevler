using SinavNotuHesaplama;

bool isProgramRunning = true;

while (isProgramRunning)
{
  string menuOption = InputHelper.GetStringMenuOption("Welcome!\nCalculate grade >> \"H\"\nExit >> \"E\"");

  switch (menuOption.ToLower())
  {
    case "h":
      string className = InputHelper.GetStringOption("Enter class name >>");
      int gradeNumber = InputHelper.GetValidIntOption("Enter number of grades that you want to assign >>");
      int totalPercentage = 100;
      double totalGrade = 0.0;
      for (int i = 1; i <= gradeNumber; i++)
      {
        int grade = InputHelper.GetValidGradeOption($"Enter {i}. grade >>", i);

        int percentageOfGrade = InputHelper.GetValidPercentageOption($"Enter percentage of {i}. grade. Remaining percentage is {totalPercentage}", i, totalPercentage);


        if (i == gradeNumber)
        {
          while (totalPercentage - percentageOfGrade != 0)
          {
            Console.WriteLine($"Sum of percenteges must be 100. Your remaining percentage is {totalPercentage}");
            percentageOfGrade = InputHelper.GetValidIntOption($"Enter percentage of {i}. grade >>");
          }
        }

        totalPercentage -= percentageOfGrade;

        totalGrade += grade * ((double)percentageOfGrade / 100);
      }

      LetterGrade.FindLetterGrade(totalGrade, className);
      break;
    case "e":
      Console.WriteLine("Exiting...");
      isProgramRunning = false;
      break;
    default:
      break;
  }
}
