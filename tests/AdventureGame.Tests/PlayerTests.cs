
using AdventureGame;

namespace AdventureGame.Tests;

public class PlayerTests
{
    private static (Room entrance, Room gallery, Room archive) CreateDungeon()
    {
        Room entrance = new Room("Entrance", "The entrance.");
        Room gallery = new Room("Gallery", "The gallery.");
        Room archive = new Room("Archive", "The archive.");

        entrance.Connect(Room.EAST, gallery);
        gallery.Connect(Room.NORTH, archive);

        return (entrance, gallery, archive);
    }

    [Fact]
    public void Constructor_StartsPlayerInStartingRoom()
    {
        var (entrance, _, _) = CreateDungeon();
        Player player = new Player(entrance);

        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void TryMove_EastMovesPlayerToGallery()
    {
        var (entrance, gallery, _) = CreateDungeon();
        Player player = new Player(entrance);

        bool moved = player.TryMove(Room.EAST, out string message);

        Assert.True(moved);
        Assert.Same(gallery, player.CurrentRoom);
        Assert.Contains("Gallery", message);
    }

    [Fact]
    public void TryMove_IntoMissingExitReturnsFalse()
    {
        var (entrance, _, _) = CreateDungeon();
        Player player = new Player(entrance);

        bool moved = player.TryMove(Room.NORTH, out string message);

        Assert.False(moved);
        Assert.Same(entrance, player.CurrentRoom);
        Assert.Contains("no exit", message);
    }

    [Fact]
    public void TryMove_WithUnsupportedDirectionReturnsFalse()
    {
        var (entrance, _, _) = CreateDungeon();
        Player player = new Player(entrance);

        bool moved = player.TryMove("UP", out string message);

        Assert.False(moved);
        Assert.Same(entrance, player.CurrentRoom);
        Assert.Contains("Unknown direction", message);
    }

    [Fact]
    public void TryMove_CanMakeRoundTrip()
    {
        var (entrance, gallery, _) = CreateDungeon();
        Player player = new Player(entrance);

        player.TryMove(Room.EAST, out _);
        player.TryMove(Room.WEST, out _);

        Assert.Same(entrance, player.CurrentRoom);
    }

    [Fact]
    public void ReadingCurrentRoomDoesNotChangeLocation()
    {
        var (entrance, _, _) = CreateDungeon();
        Player player = new Player(entrance);

        Room current = player.CurrentRoom;

        Assert.Same(entrance, current);
        Assert.Same(entrance, player.CurrentRoom);
    }
}
