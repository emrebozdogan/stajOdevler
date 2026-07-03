using basit_hesap_makinesi;

Console.WriteLine("Welcome to basic calculator app");

bool isProgramRunning = true;

while (isProgramRunning)
{
  string input = InputHelper.GetMenuInput("For add operation -> 1\nFor substraction operation -> 2\nFor multiplication operation -> 3\nFor divide operation -> 4\nFor mod operation -> 5\nFor exit -> 0", "1", "2", "3", "4", "5", "0");

  double firstNumber;
  double secondNumber;
  double result;

  switch (input)
  {
    case "1":
      firstNumber = InputHelper.GetOperationValue("Enter first number for adding operation:");
      secondNumber = InputHelper.GetOperationValue("Enter second number for adding operation:");

      result = Operations.Add(firstNumber, secondNumber);
      Console.WriteLine($"Result: {result}\n");

      break;
    case "2":
      firstNumber = InputHelper.GetOperationValue("Enter first number for substraction operation:");
      secondNumber = InputHelper.GetOperationValue("Enter second number for substraction operation:");

      result = Operations.Subtraction(firstNumber, secondNumber);
      Console.WriteLine($"Result: {result}\n");

      break;
    case "3":
      firstNumber = InputHelper.GetOperationValue("Enter first number for multiplication operation:");
      secondNumber = InputHelper.GetOperationValue("Enter second number for multiplication operation:");

      result = Operations.Multiplication(firstNumber, secondNumber);
      Console.WriteLine($"Result: {result}\n");

      break;
    case "4":
      firstNumber = InputHelper.GetOperationValue("Enter first number for division operation:");
      secondNumber = InputHelper.GetOperationValue("Enter second number for division operation:");
      while (secondNumber == 0)
      {
        secondNumber = InputHelper.GetOperationValue("Second number cannot be 0:");
      }
      result = Operations.Division(firstNumber, secondNumber);
      Console.WriteLine($"Result: {result}\n");

      break;
    case "5":
      firstNumber = InputHelper.GetOperationValue("Enter first number for mod operation:");
      secondNumber = InputHelper.GetOperationValue("Enter second number for mod operation:");

      result = Operations.Mod((int)firstNumber, (int)secondNumber);
      Console.WriteLine($"Result: {result}\n");

      break;
    case "0":
      Console.WriteLine("Program is closing...");
      isProgramRunning = false;
      break;

  }
}