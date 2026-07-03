namespace pascal_ucgeni;

public static class PascalTriangle
{
  public static void Make(int row)
  {

    List<int> oldRow = new List<int> { 1 };
    for (int i = 0; i < row; i++)
    {
      List<int> currentRow = new List<int> { };
      for (int j = 0; j <= i; j++)
      {
        if (j == 0 || j == i)
        {
          currentRow.Add(1);
        }
        else
        {
          currentRow.Add(oldRow[j - 1] + oldRow[j]);
        }
      }

      for (int space = 0; space < row - i; space++)
      {
        Console.Write(" ");
      }

      foreach (int number in currentRow)
      {
        Console.Write($"{number} ");
      }
      Console.WriteLine();
      oldRow = currentRow;
    }
  }
}