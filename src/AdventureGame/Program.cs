
namespace AdventureGame;

public class Program
{
    private const string QUIT = "QUIT";
    private const string LOOK = "LOOK";
    private const string GO = "GO";
    private const string TAKE = "TAKE";
    private const string DROP = "DROP";
    private const string INVENTORY = "INVENTORY";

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
                Console.WriteLine(
                    $"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
                    $"{DROP} <item name>, {INVENTORY}, or {QUIT}.");
                continue;
            }

            string[] words = normalized.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries);

            string command = words[0];

            string target = words.Length > 1
                ? string.Join(" ", words, 1, words.Length - 1)
                : "";

            string? syntaxError = null;

            // PHASE 1: Check the command and its argument structure.
            if (command == QUIT || command == LOOK || command == INVENTORY)
            {
                if (words.Length != 1)
                {
                    syntaxError = $"{command} takes no arguments.";
                }
            }
            else if (command == GO)
            {
                if (words.Length != 2)
                {
                    syntaxError = $"Use {GO} followed by one direction.";
                }
            }
            else if (command == TAKE || command == DROP)
            {
                if (words.Length < 2)
                {
                    syntaxError = $"Use {command} followed by an item name.";
                }
            }
            else
            {
                syntaxError =
                    $"Unknown command. Use {GO} <direction>, {LOOK}, " +
                    $"{TAKE} <item name>, {DROP} <item name>, " +
                    $"{INVENTORY}, or {QUIT}.";
            }

            if (syntaxError is not null)
            {
                Console.WriteLine(syntaxError);
                continue;
            }

            // PHASE 2: Check whether the Grue attacks.
            bool safeInDarkness =
                command == QUIT ||
                (command == GO && target == player.ReturnDirection);

            if (!player.CurrentRoom.IsLit && !safeInDarkness)
            {
                Console.WriteLine(DescribeGrueEncounter(command));
                Console.WriteLine(
                    "A Grue devours you. You have been defeated.");
                break;
            }

            // PHASE 3: Execute the normal command.
            if (command == QUIT)
            {
                Console.WriteLine("You leave the dungeon.");
                break;
            }
            else if (command == LOOK)
            {
                ShowRoom(player.CurrentRoom);
            }
            else if (command == INVENTORY)
            {
                ShowInventory(player);
            }
            else if (command == GO)
            {
                bool moved = player.TryMove(target, out string message);
                Console.WriteLine(message);

                if (moved)
                {
                    ShowRoom(player.CurrentRoom);
                }
                else
                {
                    Console.WriteLine(
                        $"You remain in {player.CurrentRoom.Name}.");
                }
            }
            else if (command == TAKE)
            {
                player.TryTake(target, out string message);
                Console.WriteLine(message);
            }
            else if (command == DROP)
            {
                player.TryDrop(target, out string message);
                Console.WriteLine(message);
            }
        }
    }

        public static string NormalizeInput(string? input)    
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    private static void ShowRoom(Room room)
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

    private static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is empty.");
            return;
        }

        Console.WriteLine(
            $"Inventory: {string.Join(", ", player.Inventory.Select(item => item.Name))}");
    }

    private static string DescribeGrueEncounter(string command)
    {
        if (command == GO)
        {
            return "You rush blindly ahead and stumble upon an angry woken-up beast.";
        }

        if (command == INVENTORY)
        {
            return "You rummage through your belongings looking for something, but something else finds you first.";
        }

        if (command == DROP)
        {
            return "You drop one of your belongings. The sound it makes echoes and serves as a beacon for the thing that lurks in the darkness.";
        }

        if (command == TAKE)
        {
            return "You reach into the blackness. Something reaches back.";
        }

        return "As you look into the darkness, the darkness stares back at you.";
    }
}
