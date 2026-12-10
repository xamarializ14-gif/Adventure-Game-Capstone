
using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class TreasureChestTests
{
    [Fact]
    public void Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Item key = new Item("Chest Key", "The correct key.");
        Item lookalike = new Item("Chest Key", "A different key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);

        hall.PlaceChest(chest);
        hall.PlaceItem(lookalike);
        Player player = new Player(hall);

        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, treasure));
        Assert.False(player.TryTake("Treasure", out _));
        Assert.False(player.TryTake("Treasure Chest", out _));
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(player.Carries(lookalike));
        Assert.False(chest.TryOpen(player, out string message));
        Assert.Contains("locked", message);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, treasure));
    }

    [Fact]
    public void Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);

        hall.PlaceChest(chest);
        hall.PlaceItem(key);
        Player player = new Player(hall);
        IOpenable selected = chest;

        Assert.False(selected.TryOpen(player, out _));
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(selected.TryOpen(player, out string opened));
        Assert.Contains("Inner Hall", opened);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.Null(chest.ContainedTreasure);
        Assert.Single(hall.Items);
        Assert.Same(treasure, hall.Items[0]);
        Assert.True(player.Carries(key));
        Assert.False(selected.TryOpen(player, out string again));
        Assert.Contains("already open", again);
        Assert.Single(hall.Items);

        Assert.True(player.TryTake("Treasure", out _));
        Assert.Empty(hall.Items);
        Assert.True(player.Carries(treasure));
        Assert.True(player.Carries(key));
        Assert.Equal(2, player.Inventory.Count);
    }

    [Fact]
    public void Chest_UnplacedAndRemoteCallsCannotReleaseTreasure()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Room other = new Room("Storage", "Another lit room.");

        hall.Connect(Room.EAST, other);

        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);
        Player player = new Player(hall);

        Assert.False(chest.TryOpen(player, out _));
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Empty(hall.Items);

        hall.PlaceChest(chest);
        Assert.True(player.TryMove(Room.EAST, out _));

        Assert.Same(other, player.CurrentRoom);
        Assert.False(chest.TryOpen(player, out _));
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Empty(hall.Items);
    }

    [Fact]
    public void Room_RejectsWrongOrDuplicateChestPlacement()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Room other = new Room("Storage", "Another lit room.");
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);

        Assert.Throws<InvalidOperationException>(() => other.PlaceChest(chest));
        hall.PlaceChest(chest);
        Assert.Throws<InvalidOperationException>(() => hall.PlaceChest(chest));
        Assert.Same(chest, hall.Chest);
        Assert.Null(other.Chest);
    }

    [Fact]
    public void Room_FindOpenableRetainsIronDoorAndFindsTheChest()
    {
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room storage = new Room("Storage", "A lit storage room.");

        gallery.Connect(Room.EAST, storage);

        Item ironKey = new Item("Iron Key", "A cold iron key.");
        Door door = new Door("Iron Door", ironKey);

        gallery.AttachDoor(Room.EAST, door);
        gallery.PlaceItem(ironKey);

        Player player = new Player(gallery);

        IOpenable? found = gallery.FindOpenable("IRON DOOR");

        Assert.Same(door, found);
        Assert.False(found!.TryOpen(player, out _));

        Assert.True(player.TryTake("Iron Key", out _));
        Assert.True(found.TryOpen(player, out _));
        Assert.True(door.IsOpen);

        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(storage, player.CurrentRoom);

        Item chestKey = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");

        TreasureChest chest = new TreasureChest(
            "Treasure Chest", storage, chestKey, treasure);

        storage.PlaceChest(chest);

        Assert.Same(chest, storage.FindOpenable("treasure chest"));
        Assert.Null(gallery.FindOpenable("Treasure Chest"));
    }

    [Fact]
    public void VictoryCondition_RequiresTheDesignatedTreasureReference()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Item treasure = new Item("Treasure", "The objective.");
        Item lookalike = new Item("Treasure", "A different object.");
        Player player = new Player(hall);

        hall.PlaceItem(lookalike);
        Assert.True(player.TryTake("Treasure", out _));
        Assert.True(player.Carries(lookalike));
        Assert.False(player.Carries(treasure));

        hall.PlaceItem(treasure);
        Assert.True(player.TryTake("Treasure", out _));
        Assert.True(player.Carries(treasure));
    }

    [Fact]
    public void Chest_IsHiddenInUnlitRoomAndDoesNotEnterItemCollection()
    {
        Room hall = new Room("Inner Hall", "A dark hall.", false);
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);

        hall.PlaceChest(chest);
        Player player = new Player(hall);

        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, chest));
        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, treasure));

        TextWriter originalOutput = Console.Out;
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetOut(output);
            Program.ShowRoom(player);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        string displayedRoom = output.ToString();

        Assert.Contains("dark", displayedRoom, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Treasure Chest", displayedRoom);
        Assert.DoesNotContain("A dark hall.", displayedRoom);
    }
}
