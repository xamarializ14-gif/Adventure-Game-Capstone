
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

    public PlayerHealth Health { get; private set; } = PlayerHealth.Healthy;

    public bool IsDefeated => Health == PlayerHealth.Defeated;

    public Player(Room startingRoom)
    {
        CurrentRoom = startingRoom;
    }

    public void Defeat()
    {
        Health = PlayerHealth.Defeated;
    }

    public PlayerHealth ReceiveGoblinAttack()
    {
        Health = Health == PlayerHealth.Healthy
            ? PlayerHealth.Wounded
            : PlayerHealth.Defeated;

        return Health;
    }

    public bool TryMove(string direction, out string message)
    {
        return TryMove(direction, out message, out _);
    }

    public bool TryMove(string direction, out string message, out bool fatalEncounter)
    {
        fatalEncounter = false;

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

        Goblin? guard = CurrentRoom.FindGuard(direction);

        if (guard is not null &&
            guard.TryBlockPassage(this, direction, out message, out fatalEncounter))
        {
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

    public bool Carries(Item item)
    {
        foreach (Item carried in _inventory)
        {
            if (ReferenceEquals(carried, item))
            {
                return true;
            }
        }

        return false;
    }

    public bool TryRecoverWithPotion(Potion potion, out string message)
    {
        ArgumentNullException.ThrowIfNull(potion);

        if (!Carries(potion))
        {
            message = $"You must carry the {potion.Name} to use it.";
            return false;
        }

        if (Health != PlayerHealth.Wounded)
        {
            message = "You are already Healthy. The Potion is not needed.";
            return false;
        }

        int index = _inventory.FindIndex(item => ReferenceEquals(item, potion));
        _inventory.RemoveAt(index);

        Health = PlayerHealth.Healthy;

        message = "You drink the Potion and recover. You are Healthy.";
        return true;
    }
}
