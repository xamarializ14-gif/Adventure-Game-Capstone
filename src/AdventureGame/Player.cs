
namespace AdventureGame;

public class Player
{
    private readonly List<Item> _inventory = new List<Item>();

    public Room CurrentRoom { get; private set; }

    public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

    public string? ReturnDirection { get; private set; }

    public Player(Room startingRoom)
    {
        CurrentRoom = startingRoom;
    }

    public bool TryMove(string direction, out string message)
    {
        string[] validDirections = { "NORTH", "SOUTH", "EAST", "WEST" };

        if (!validDirections.Contains(direction))
        {
            message = $"Unknown direction: {direction}.";
            return false;
        }

        Room? destination = CurrentRoom.GetNeighbor(direction);

        if (destination is null)
        {
            message = $"There is no exit {direction} from {CurrentRoom.Name}.";
            return false;
        }

        string? returnDirection = direction switch
        {
            "NORTH" => "SOUTH",
            "SOUTH" => "NORTH",
            "EAST" => "WEST",
            "WEST" => "EAST",
            _ => null
        };

        CurrentRoom = destination;
        ReturnDirection = returnDirection;

        message = $"You move {direction} to {CurrentRoom.Name}.";
        return true;
    }

    public bool TryTake(string itemName, out string message)
    {
        Item? item = CurrentRoom.FindItem(itemName);

        if (item is null)
        {
            message = $"There is no {itemName} here.";
            return false;
        }

        CurrentRoom.RemoveItem(item);
        _inventory.Add(item);

        message = $"You take the {item.Name}.";
        return true;
    }

    public bool TryDrop(string itemName, out string message)
    {
        Item? item = FindItem(itemName);

        if (item is null)
        {
            message = $"You are not carrying {itemName}.";
            return false;
        }

        _inventory.Remove(item);
        CurrentRoom.PlaceItem(item);

        message = $"You drop the {item.Name}.";
        return true;
    }

    public Item? FindItem(string itemName)
    {
        return _inventory.Find(item =>
            string.Equals(
                item.Name,
                itemName,
                StringComparison.OrdinalIgnoreCase));
    }
}
