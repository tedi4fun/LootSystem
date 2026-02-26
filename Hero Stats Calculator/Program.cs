
void PrintHeroes(string[] playerList, int[] playerDMG)
{
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine($"{playerList[i]} - {playerDMG[i]}");
    }
}

int TotalDamage(int[] playerDMG)
{

    int totalDamage = 0;

    for (int i = 0; i < 3; i++)
    {
        totalDamage += playerDMG[i];
    }
    return totalDamage;
}


string FindTedi(string[] playerList, int[] PlayerDMG)
{
    int strongest = PlayerDMG[0];
    string strongestPlayer = playerList[0];
    for (int i = 0; i < 3; i++)
    {
        if (PlayerDMG[i] > strongest )
        {
            strongest = PlayerDMG[i];
            strongestPlayer = playerList[i];
        }
    }
    return strongestPlayer;
}


string[] playerList = new string[3];

int[] playerDMG = new int[3];

for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Enter Character Name: ");
    playerList[i] = Console.ReadLine();

    Console.WriteLine("Enter DPS: ");
    playerDMG[i] = int.Parse(Console.ReadLine());

}

PrintHeroes(playerList, playerDMG);

int totalDamage = TotalDamage(playerDMG);
Console.WriteLine($"Total DMG is: {totalDamage}");


string strongestPlayer = FindTedi(playerList, playerDMG);
Console.WriteLine($"{strongestPlayer} is stronK");


