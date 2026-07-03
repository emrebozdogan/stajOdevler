namespace hafizaKartOyunu;

public static class Screen
{
  // 4x4 1-16 ekran
  public static void ScreenWriter(List<string> screen)
  {
    for (int i = 0; i < screen.Count; i++)
    {
      if ((i + 1) % 4 == 0)
      {
        Console.Write($"| {screen[i],-2} |\n");
        Console.WriteLine();
      }
      else
      {
        Console.Write($"| {screen[i],-2} ");
      }
    }
  }
}