
namespace AdventureGame;

using static AdventureGame.ICommand;
using static AdventureGame.Room;
using System.Collections.Generic;

public class Program
{
    private const string QUIT = "QUIT";

    public static void Main()
    {
        Console.WriteLine("Adventure Game — Darkness and Grue Lab");

        // Create the rooms.
        Room entrance = new Room(
            "Entrance",
            "The entrance to a mysterious dungeon.");

        Room gallery = new Room(
            "Gallery",
            "A long gallery lined with faded banners.");

        Room archive = new Room(
            "Archive",
            "An archive whose shelves hold dust-covered chronicles.",
            false);

        // Connect the rooms.
        entrance.Connect("EAST", gallery);
        gallery.Connect("NORTH", archive);

        // Place items in the rooms.
        gallery.PlaceItem(new Item("Old Coin", "An old coin."));
        gallery.PlaceItem(new Item("Copper Ring", "A copper ring."));
        archive.PlaceItem(new Item("Brass Token", "A brass token."));

        // Create the player.
        Player player = new Player(entrance);

        IReadOnlyList<ICommand> commands = new ICommand[]
                {
                    new GoCommand(),
                    new LookCommand(),
                    new TakeCommand(),
                    new DropCommand(),
                    new InventoryCommand()
                };

        Console.WriteLine(
            $"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
            $"{DROP} <item name>, {INVENTORY}, or {QUIT}.");

        ShowRoom(player.CurrentRoom);


while (true)
{
    Console.Write("> ");
    string normalized = NormalizeInput(Console.ReadLine());

    if (normalized.Length == 0)
    {
        Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
            $"{DROP} <item name>, {INVENTORY}, or {QUIT}.");
        continue;
    }

    string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    string verb = words[0];
    string target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : "";

    if (verb == QUIT)
    {
        if (words.Length != 1)
        {
            Console.WriteLine($"{QUIT} takes no arguments.");
            continue;
        }

        Console.WriteLine("You leave the dungeon.");
        break;
    }

    ICommand? selected = FindCommand(verb, commands);

    if (selected is null)
    {
        Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
            $"{DROP} <item name>, {INVENTORY}, or {QUIT}.");
        continue;
    }

    if (!selected.HasValidArguments(words, out string syntaxMessage))
    {
        Console.WriteLine(syntaxMessage);
        continue;
    }

    bool safeRetreat = verb == GO && target == player.ReturnDirection;

    if (!player.CurrentRoom.IsLit && !safeRetreat)
    {
        Console.WriteLine(selected.DescribeInterruptedAttempt());
        Console.WriteLine("A Grue devours you. You have been defeated.");
        break;
    }

    selected.Execute(player, target);
}

    }

        private static ICommand? FindCommand(string verb, IReadOnlyList<ICommand> commands)
        {
            foreach (ICommand candidate in commands)
            {
                if (candidate.Verb == verb)
                {
                    return candidate;
                }
            }

            return null;
        }

        public static string NormalizeInput(string? input)    
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    public static void ShowRoom(Room room)
    {
        if (!room.IsLit)
        {
            Console.WriteLine(
                "It is dark. You cannot see the room or its contents.");
            return;
        }

        Console.WriteLine($"{room.Name}: {room.Description}");

        Console.WriteLine(
            $"  NORTH: {room.GetNeighbor("NORTH")?.Name ?? "(none)"}");
        Console.WriteLine(
            $"  SOUTH: {room.GetNeighbor("SOUTH")?.Name ?? "(none)"}");
        Console.WriteLine(
            $"   EAST: {room.GetNeighbor("EAST")?.Name ?? "(none)"}");
        Console.WriteLine(
            $"   WEST: {room.GetNeighbor("WEST")?.Name ?? "(none)"}");

        if (room.Items.Count > 0)
        {
            Console.WriteLine(
                $"  Items: {string.Join(", ", room.Items.Select(item => item.Name))}");
        }
        else
        {
            Console.WriteLine("  Items: (none)");
        }
    }

    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is empty.");
            return;
        }

        Console.WriteLine(
            $"Inventory: {string.Join(", ", player.Inventory.Select(item => item.Name))}");
    }
}
