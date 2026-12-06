using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class LeverTests
{
	private static (Room Storage, Room Workshop, Lever Lever, Player Player) CreateScenario()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, NORTH);
		storage.PlaceInteractable(lever);
		return (storage, workshop, lever, new Player(storage));
	}

	[Fact]
	public void Lever_StartsInactive_AndPassageIsMissing()
	{
		var (storage, workshop, lever, _) = CreateScenario();

		Assert.False(lever.IsActivated);
		Assert.Null(storage.GetNeighbor(NORTH));
		Assert.Null(workshop.GetNeighbor(SOUTH));
	}

	[Fact]
	public void TryActivate_ConnectsBothRoomsOnce_AndRepeatChangesNothing()
	{
		var (storage, workshop, lever, _) = CreateScenario();

		Assert.True(lever.TryActivate(out string first));
		Assert.Contains("A new passage opens to the NORTH.", first);
		Assert.True(lever.IsActivated);
		Assert.Same(workshop, storage.GetNeighbor(NORTH));
		Assert.Same(storage, workshop.GetNeighbor(SOUTH));

		Assert.False(lever.TryActivate(out string second));
		Assert.Contains("already opened the passage", second);
		Assert.Same(workshop, storage.GetNeighbor(NORTH));
	}

	[Fact]
	public void ActivatedPassage_IsTraversableBothWays_WithSameRoomObjects()
	{
		var (storage, workshop, lever, player) = CreateScenario();

		Assert.False(player.TryMove(NORTH, out _));
		lever.TryActivate(out _);
		Assert.True(player.TryMove(NORTH, out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(SOUTH, player.ReturnDirection);
		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Same(lever, Assert.Single(storage.Interactables));
	}

	[Fact]
	public void Constructor_RejectsInvalidConfiguration()
	{
		Room a = new Room("A", "Room A.");
		Room b = new Room("B", "Room B.");

		Assert.Throws<ArgumentNullException>(() => new Lever("L", null!, b, NORTH));
		Assert.Throws<ArgumentNullException>(() => new Lever("L", a, null!, NORTH));
		Assert.Throws<ArgumentException>(() => new Lever("L", a, b, "UP"));
		Assert.Throws<InvalidOperationException>(() => new Lever("L", a, a, NORTH));
	}

	[Fact]
	public void PlaceInteractable_RejectsDuplicateNames_AndLeversStayOutOfItems()
	{
		var (storage, workshop, _, _) = CreateScenario();

		Assert.Throws<InvalidOperationException>(() => storage.PlaceInteractable(new Lever("LEVER", storage, workshop, EAST)));
		Assert.Empty(storage.Items);
		Assert.False(new Player(storage).TryTake("Lever", out _));
	}

	[Fact]
	public void InteractCommand_FollowsInterfaceAndReportsMissingTargets()
	{
		var (storage, workshop, lever, player) = CreateScenario();
		ICommand interact = new InteractCommand();

		Assert.Equal(ICommand.INTERACT, interact.Verb);
		Assert.False(interact.HasValidArguments(new[] { ICommand.INTERACT }, out _));
		Assert.True(interact.HasValidArguments(new[] { ICommand.INTERACT, "LEVER" }, out _));

		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();
		try
		{
			Console.SetOut(output);
			interact.Execute(player, "IRON DOOR");
			interact.Execute(player, "lever");
			interact.Execute(player, "LEVER");
		}
		finally
		{
			Console.SetOut(original);
		}

		string text = output.ToString();
		Assert.Contains("You cannot interact with IRON DOOR here.", text);
		Assert.Contains("You pull the Lever.", text);
		Assert.Contains("already opened the passage", text);
		Assert.Same(workshop, storage.GetNeighbor(NORTH));
		Assert.True(lever.IsActivated);
	}
}
