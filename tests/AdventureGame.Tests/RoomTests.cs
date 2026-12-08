
using AdventureGame;

namespace AdventureGame.Tests;

public class RoomTests
{
    public static (Room entrance, Room gallery, Room archive) CreateDungeon()    
    {
        Room entrance = new Room("Entrance", "The entrance.");
        Room gallery = new Room("Gallery", "The gallery.");
        Room archive = new Room("Archive", "The archive.");

        entrance.Connect(Room.EAST, gallery);
        gallery.Connect(Room.NORTH, archive);

        return (entrance, gallery, archive);
    }

    [Fact]
    public void CreateDungeon_CreatesThreeDistinctRooms()
    {
        var (entrance, gallery, archive) = CreateDungeon();

        Assert.NotSame(entrance, gallery);
        Assert.NotSame(gallery, archive);
        Assert.NotSame(entrance, archive);
    }

    [Fact]
    public void Connect_UsesTheSameRoomReference()
    {
        var (entrance, gallery, _) = CreateDungeon();

        Assert.Same(gallery, entrance.East);
    }

    [Fact]
    public void Connect_CreatesReciprocalConnections()
    {
        var (entrance, gallery, archive) = CreateDungeon();

        Assert.Same(gallery, entrance.East);
        Assert.Same(entrance, gallery.West);
        Assert.Same(archive, gallery.North);
        Assert.Same(gallery, archive.South);
    }

    [Fact]
    public void MissingExits_AreNull()
    {
        var (entrance, _, archive) = CreateDungeon();

        Assert.Null(entrance.North);
        Assert.Null(entrance.South);
        Assert.Null(entrance.West);
        Assert.Null(archive.North);
        Assert.Null(archive.East);
    }

    [Fact]
    public void GetNeighbor_DoesNotChangeConnections()
    {
        var (entrance, gallery, _) = CreateDungeon();

        Room? neighbor = entrance.GetNeighbor(Room.EAST);

        Assert.Same(gallery, neighbor);
        Assert.Same(gallery, entrance.East);
    }
}
