
using System;
using Xunit;

namespace AdventureGame.Tests;

public class GoblinTests
{
    [Fact]
    public void Defeat_TransitionsDirectlyToTerminalHealth()
    {
        Room room = new Room("Workshop", "A workshop.");
        Player player = new Player(room);

        player.Defeat();

        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.True(player.IsDefeated);
    }

    [Fact]
    public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
    {
        Room workshop = new Room("Workshop", "A workshop.");
        Room innerHall = new Room("Inner Hall", "A hall.");

        workshop.Connect(Room.EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(workshop);

        bool firstMove = player.TryMove(
            Room.EAST,
            out string firstMessage,
            out bool firstFatal);

        Assert.False(firstMove);
        Assert.False(firstFatal);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);
        Assert.Contains("Wounded", firstMessage);

        bool secondMove = player.TryMove(
            Room.EAST,
            out string secondMessage,
            out bool secondFatal);

        Assert.False(secondMove);
        Assert.True(secondFatal);
        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.True(player.IsDefeated);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);
        Assert.Contains("defeated", secondMessage);
    }

    [Fact]
    public void WoundedPlayer_CanLeaveThroughUnguardedExit()
    {
        Room workshop = new Room("Workshop", "A workshop.");
        Room innerHall = new Room("Inner Hall", "A hall.");
        Room storage = new Room("Storage", "A storeroom.");

        workshop.Connect(Room.EAST, innerHall);
        workshop.Connect(Room.SOUTH, storage);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(workshop);

        player.TryMove(Room.EAST, out _);

        bool moved = player.TryMove(Room.SOUTH, out string message);

        Assert.True(moved);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Same(storage, player.CurrentRoom);
        Assert.Equal(Room.NORTH, player.ReturnDirection);
        Assert.Contains("Storage", message);
    }

    [Fact]
    public void Placement_RejectsMissingExitAndDuplicateGuard()
    {
        Room workshop = new Room("Workshop", "A workshop.");

        Goblin missingExit = new Goblin("Missing Exit", Room.EAST);

        Assert.Throws<InvalidOperationException>(
            () => workshop.PlaceGoblin(missingExit));

        Room innerHall = new Room("Inner Hall", "A hall.");
        workshop.Connect(Room.EAST, innerHall);

        Goblin first = new Goblin("First Goblin", Room.EAST);
        Goblin second = new Goblin("Second Goblin", Room.EAST);

        workshop.PlaceGoblin(first);

        Assert.Throws<InvalidOperationException>(
            () => workshop.PlaceGoblin(second));
    }

    [Fact]
    public void Placement_AllowsDifferentGuardsOnDistinctExits()
    {
        Room workshop = new Room("Workshop", "A workshop.");
        Room innerHall = new Room("Inner Hall", "A hall.");
        Room storage = new Room("Storage", "A storeroom.");

        workshop.Connect(Room.EAST, innerHall);
        workshop.Connect(Room.SOUTH, storage);

        Goblin eastGoblin = new Goblin("East Goblin", Room.EAST);
        Goblin southGoblin = new Goblin("South Goblin", Room.SOUTH);

        workshop.PlaceGoblin(eastGoblin);
        workshop.PlaceGoblin(southGoblin);

        Assert.Equal(2, workshop.Goblins.Count);
        Assert.Same(eastGoblin, workshop.FindGuard(Room.EAST));
        Assert.Same(southGoblin, workshop.FindGuard(Room.SOUTH));
    }

    [Fact]
    public void UnplacedGoblin_CannotAttackUntilRegistered()
    {
        Room workshop = new Room("Workshop", "A workshop.");
        Room innerHall = new Room("Inner Hall", "A hall.");

        workshop.Connect(Room.EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        Player player = new Player(workshop);

        bool blocked = goblin.TryBlockPassage(
            player,
            Room.EAST,
            out string message,
            out bool fatal);

        Assert.False(blocked);
        Assert.False(fatal);
        Assert.Equal(string.Empty, message);
        Assert.Equal(PlayerHealth.Healthy, player.Health);

        workshop.PlaceGoblin(goblin);

        blocked = goblin.TryBlockPassage(
            player,
            Room.EAST,
            out message,
            out fatal);

        Assert.True(blocked);
        Assert.False(fatal);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
    }

    [Fact]
    public void UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay()
    {
        Room workshop = new Room(
            "Workshop",
            "A dark workshop.",
            false);

        Room innerHall = new Room("Inner Hall", "A hall.");

        workshop.Connect(Room.EAST, innerHall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(workshop);

        Assert.False(Program.HasLight(player));

        using var output = new System.IO.StringWriter();
        Console.SetOut(output);

        try
        {
            Program.ShowRoom(player);
        }
        finally
        {
            Console.SetOut(new System.IO.StreamWriter(
                Console.OpenStandardOutput())
            {
                AutoFlush = true
            });
        }

        Assert.DoesNotContain("Goblin", output.ToString());
        Assert.Contains("It is dark", output.ToString());
    }
}
