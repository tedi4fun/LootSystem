



int sumNumbers(int a, int b)
{
    return a + b;
}

double CalculateDMG(double attack, int hits)
{
    double dps = attack * hits;
    return dps;
}

void Speak(string msg)
{
    Console.WriteLine($"user says {msg}");
}


int sum = sumNumbers(6, 7);
int sum2 = sumNumbers(3, 4);
Console.WriteLine(sum);
Console.WriteLine(sum2);

Speak("Hi");






string[] bossList = {"Lich King","Ragnaros","Onyxia"};

string[] lichKing = {"Sword of Arthas", "Frostbolt Staff", "Shadowfang", "tupiq mount", "na bojidar noja"};

string[] ragnaros = {"Cloak of Invisibility", "Ring of Power", "Dragon Scale Shield", "na kris shapkata LEGENDARY", "andrei"};

string[] onyxia = {"Boots of Speed", "Helm of Domination", "Gloves of the Mage", "Amulet of Light", "glavata na yamaeca", "rucete na glasfazer", "tedoMage robata"};

string[] inventory = new string[6];

int invCounter = 0;

int bossDrops = 0;

bool isInventoryFull = false;

Random rand = new Random();

while (!isInventoryFull)
{


    rand.Shuffle(lichKing);
    rand.Shuffle(ragnaros);
    rand.Shuffle(onyxia);

    Console.WriteLine("Choose a Boss: ");
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine("[" + i + "]" + bossList[i]);
    }

    int choice = int.Parse(Console.ReadLine());

    Console.WriteLine(bossList[choice]);

    if (choice == 0)
    {
        Console.WriteLine($"{bossList[choice]} Defeated");
        bossDrops = 2;
        for (int i = 0; i < bossDrops; i++)
        {
            Console.Write($"Item Dropped: {lichKing[i]} \n");
        }

        for (int i = 0; i < bossDrops; i++)
        {
            if (invCounter >= inventory.Length)
            {
                Console.WriteLine("Inventory is full");
                isInventoryFull = true;
                break;
            }
            inventory[invCounter] = lichKing[i];
            invCounter++;
        }
    }

    else if (choice == 1)
    {
        Console.WriteLine($"{bossList[choice]} Defeated");
        bossDrops = 3;
        for (int i = 0; i < bossDrops; i++)
        {
            Console.Write($"Item Dropped: {ragnaros[i]} \n");
        }

        for (int i = 0; i < bossDrops; i++)
        {
            if (invCounter >= inventory.Length)
            {
                Console.WriteLine("Inventory is full");
                isInventoryFull = true;
                break;
            }
            inventory[invCounter] = ragnaros[i];
            invCounter++;
        }

    }

    else if (choice == 2)
    {
        Console.WriteLine($"{bossList[choice]} Defeated");
        bossDrops = 1;
        for (int i = 0; i < bossDrops; i++)
        {
            Console.Write($"Item Dropped: {onyxia[i]} \n");
        }

        for (int i = 0; i < bossDrops; i++)
        {
            if (invCounter >= inventory.Length)
            {
                Console.WriteLine("Inventory is full");
                isInventoryFull = true;
                break;
            }
            inventory[invCounter] = onyxia[i];
            invCounter++;
        }
    }
}

foreach (var item in inventory)
{
    Console.WriteLine($"You got: " + item);
}