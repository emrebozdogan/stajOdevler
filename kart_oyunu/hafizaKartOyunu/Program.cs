using System.Diagnostics;
using hafizaKartOyunu;

List<string> screen = Enumerable.Range(1, 16).Select(number => number.ToString()).ToList();

List<string> cards = new List<string> { "A", "B", "C", "D", "E", "F", "G", "H", "A", "B", "C", "D", "E", "F", "G", "H" };
cards = cards.Shuffle().ToList();

Stopwatch stopwatch = new Stopwatch();

int totalSteps = 0;
int stepsForFinish = 8;

List<string> openedCards = new List<string> { };

while (stepsForFinish != 0)
{
  stopwatch.Start();
  Screen.ScreenWriter(screen);
  Console.WriteLine("--------------------------");
  int cardOne = InputHelper.GetValidNumber("Lutfen 1. Karti seciniz >>");
  while (openedCards.Contains(screen[cardOne - 1]))
  {
    cardOne = InputHelper.GetValidNumber("Acik olan bir kart sectiniz!\nLutfen 1. Karti seciniz >>");
  }
  screen[cardOne - 1] = cards[cardOne - 1];
  int cardTwo = InputHelper.GetValidNumber("Lutfen 2. Karti seciniz >>");
  while (cardOne == cardTwo)
  {
    cardTwo = InputHelper.GetValidNumber("Ayni karti secemezsiniz! Lutfen 2. Karti tekrar seciniz >>");
  }
  while (openedCards.Contains(screen[cardTwo - 1]))
  {
    cardTwo = InputHelper.GetValidNumber("Acik olan bir kart sectiniz!\nLutfen 2. Karti seciniz >>");
  }
  screen[cardTwo - 1] = cards[cardTwo - 1];
  totalSteps += 1;
  Console.WriteLine("Seciminiz:");
  Screen.ScreenWriter(screen);
  Console.WriteLine("--------------------------");
  if (cards[cardOne - 1] != cards[cardTwo - 1])
  {
    screen[cardOne - 1] = cardOne.ToString();
    screen[cardTwo - 1] = cardTwo.ToString();
  }
  else
  {
    stepsForFinish -= 1;
    openedCards.Add(screen[cardOne - 1]);
    openedCards.Add(screen[cardTwo - 1]);
  }
}

Console.WriteLine("OYUN BITTI!");
Console.WriteLine($"TOPLAM ADIM SAYISI: {totalSteps}");
stopwatch.Stop();
Console.WriteLine($"TOPLAM SURE: {stopwatch.Elapsed}");
