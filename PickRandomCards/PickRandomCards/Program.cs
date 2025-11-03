using PickRandomCards;

Console.Write("Enter the number of cards to pick: ");
string? line = Console.ReadLine();
if (int.TryParse(line, out int numberOfCards))
{
    string[] pickedCards = CardPicker.PickSomeCards(numberOfCards);
    Console.WriteLine("You picked the following cards:");
    foreach (string card in pickedCards)
    {
        Console.WriteLine(card);
    }
}