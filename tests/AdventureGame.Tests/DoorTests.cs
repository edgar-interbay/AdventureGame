using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class DoorTests
{
	private static (Room Gallery, Room Storage, Door Door, Item Key, Player Player) CreateScenario()
	{
		Room gallery = new Room("Gallery", "A lit gallery.");
		Room storage = new Room("Storage", "A lit storeroom.");
		gallery.Connect(EAST, storage);
		Item key = new Item("Iron Key", "A cold iron key.");
		Door door = new Door("Iron Door", key);
		gallery.AttachDoor(EAST, door);
		return (gallery, storage, door, key, new Player(gallery));
	}

	[Fact]
	public void Door_StartsLockedAndClosed_AndRejectsOpenWithoutKey()
	{
		var (_, _, door, _, player) = CreateScenario();

		Assert.True(door.IsLocked);
		Assert.False(door.IsOpen);
		Assert.False(door.TryOpen(player, out string message));
		Assert.Contains("locked", message);
		Assert.True(door.IsLocked);
		Assert.False(door.IsOpen);
	}

	[Fact]
	public void Door_OpensWithExactKeyAndKeyIsRetained()
	{
		var (gallery, _, door, key, player) = CreateScenario();
		gallery.PlaceItem(key);
		Assert.True(player.TryTake("Iron Key", out _));

		Assert.True(door.TryOpen(player, out string message));
		Assert.Contains("unlock and open", message);
		Assert.False(door.IsLocked);
		Assert.True(door.IsOpen);
		Assert.Same(key, Assert.Single(player.Inventory));
		Assert.False(door.TryOpen(player, out string again));
		Assert.Contains("already open", again);
	}

	[Fact]
	public void Door_RejectsLookalikeKeyWithSameName()
	{
		var (gallery, _, door, _, player) = CreateScenario();
		Item lookalike = new Item("Iron Key", "A cold iron key.");
		gallery.PlaceItem(lookalike);
		Assert.True(player.TryTake("Iron Key", out _));

		Assert.False(door.TryOpen(player, out _));
		Assert.True(door.IsLocked);
	}

	[Fact]
	public void Door_WithoutKeyOpensWhenClosed()
	{
		Door door = new Door("Wooden Door");
		Player player = new Player(new Room("Hall", "A hall."));

		Assert.False(door.IsLocked);
		Assert.True(door.TryOpen(player, out _));
		Assert.True(door.IsOpen);
	}

	[Fact]
	public void AttachDoor_SharesOneDoorAcrossBothSides_AndRejectsInvalidAttachments()
	{
		var (gallery, storage, door, _, _) = CreateScenario();

		Assert.Same(door, gallery.GetDoor(EAST));
		Assert.Same(door, storage.GetDoor(WEST));
		Assert.Throws<InvalidOperationException>(() => gallery.AttachDoor(EAST, new Door("Other")));
		Assert.Throws<InvalidOperationException>(() => gallery.AttachDoor(NORTH, new Door("Missing")));
		Assert.Same(door, gallery.GetDoor(EAST));
	}

	[Fact]
	public void TryMove_BlockedByClosedDoor_PreservesLocationAndReturnDirection()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Room storage = new Room("Storage", "A lit storeroom.");
		entrance.Connect(EAST, gallery);
		gallery.Connect(EAST, storage);
		Door door = new Door("Wooden Door");
		gallery.AttachDoor(EAST, door);
		Player player = new Player(entrance);
		Assert.True(player.TryMove(EAST, out _));

		Assert.False(player.TryMove(EAST, out string message));
		Assert.Contains("closed", message);
		Assert.Same(gallery, player.CurrentRoom);
		Assert.Equal(WEST, player.ReturnDirection);

		Assert.True(door.TryOpen(player, out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.True(player.TryMove(WEST, out _));
		Assert.Same(gallery, player.CurrentRoom);
	}

	[Fact]
	public void OpenCommand_FollowsInterfaceAndReportsMissingTargets()
	{
		var (gallery, _, door, key, player) = CreateScenario();
		ICommand open = new OpenCommand();

		Assert.Equal(ICommand.OPEN, open.Verb);
		Assert.False(open.HasValidArguments(new[] { ICommand.OPEN }, out _));
		Assert.True(open.HasValidArguments(new[] { ICommand.OPEN, "IRON", "DOOR" }, out _));

		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();
		try
		{
			Console.SetOut(output);
			open.Execute(player, "MICROPHONE");
			open.Execute(player, "IRON DOOR");
			gallery.PlaceItem(key);
			player.TryTake("Iron Key", out _);
			open.Execute(player, "iron door");
		}
		finally
		{
			Console.SetOut(original);
		}

		string text = output.ToString();
		Assert.Contains("There is no MICROPHONE to open in Gallery.", text);
		Assert.Contains("The Iron Door is locked. You need its key.", text);
		Assert.Contains("You unlock and open the Iron Door.", text);
		Assert.True(door.IsOpen);
	}
}
