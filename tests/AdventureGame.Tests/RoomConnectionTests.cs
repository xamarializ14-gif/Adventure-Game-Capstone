
using AdventureGame;

namespace AdventureGame.Tests;

public class RoomConnectionTests
{
    [Fact]
    public void Connect_RejectsOccupiedForwardDirection()
    {
        Room a = new Room("A", "Room A");
        Room b = new Room("B", "Room B");
        Room c = new Room("C", "Room C");

        a.Connect(Room.EAST, b);

        Assert.Throws<InvalidOperationException>(
            () => a.Connect(Room.EAST, c));
    }

    [Fact]
    public void Connect_RejectsOccupiedReverseDirection()
    {
        Room a = new Room("A", "Room A");
        Room b = new Room("B", "Room B");
        Room c = new Room("C", "Room C");

        a.Connect(Room.EAST, b);

        Assert.Throws<InvalidOperationException>(
            () => c.Connect(Room.EAST, b));
    }

    [Fact]
    public void Connect_RejectsConnectingRoomToItself()
    {
        Room room = new Room("Room", "A room.");

        Assert.Throws<InvalidOperationException>(
            () => room.Connect(Room.NORTH, room));
    }

    [Fact]
    public void Connect_RejectsUnknownDirection()
    {
        Room a = new Room("A", "Room A");
        Room b = new Room("B", "Room B");

        Assert.Throws<ArgumentException>(
            () => a.Connect("UP", b));
    }

    [Fact]
    public void Connect_RejectsNullNeighbor()
    {
        Room room = new Room("Room", "A room.");

        Assert.Throws<ArgumentNullException>(
            () => room.Connect(Room.NORTH, null!));
    }
}
