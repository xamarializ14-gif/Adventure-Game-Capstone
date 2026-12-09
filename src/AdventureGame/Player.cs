
using System;
using System.Collections.Generic;
using System.Linq;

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
        if (direction != Room.NORTH &&
            direction != Room.SOUTH &&
            direction != Room.EAST &&
            direction != Room.WEST)
        {
            message = $"Unknown direction {direction}. Choose NORTH, SOUTH, EAST, or WEST.";
            return false;
        }

        Room? destination = CurrentRoom.GetNeighbor(direction);

        if (destination is null)
        {
            message = $"There is no exit {direction} from {CurrentRoom.Name}.";
            return false;
        }

        Door? door = CurrentRoom.GetDoor(direction);

        if (door is not null && !door.IsOpen)
        {
            message = $"The {door.Name} is closed. You cannot pass.";
            return false;
        }

        ReturnDirection = direction switch
        {
            Room.NORTH => Room.SOUTH,
            Room.SOUTH => Room.NORTH,
            Room.EAST => Room.WEST,
            Room.WEST => Room.EAST,
            _ => throw new InvalidOperationException("Unsupported movement direction.")
        };

        CurrentRoom = destination;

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
