using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class TreasureChestTests
{
	private static (Room Hall, TreasureChest Chest, Item Key, Item Treasure, Player Player) CreateScenario()
	{
		Room hall = new Room("Inner Hall", "A lit hall.");
		Item key = new Item("Chest Key", "A small brass key.");
		Item treasure = new Item("Treasure", "A golden relic.");
		TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);
		hall.PlaceItem(key);
		hall.PlaceChest(chest);
		return (hall, chest, key, treasure, new Player(hall));
	}

	[Fact]
	public void Chest_StartsLockedAndClosed_WithTreasureOutsideTheRoom()
	{
		var (hall, chest, _, treasure, player) = CreateScenario();

		Assert.True(chest.IsLocked);
		Assert.False(chest.IsOpen);
		Assert.Same(treasure, chest.ContainedTreasure);
		Assert.Null(hall.FindItem("Treasure"));
		Assert.False(player.TryTake("Treasure", out _));
	}

	[Fact]
	public void Open_WithoutKey_FailsAndChangesNothing()
	{
		var (hall, chest, _, treasure, player) = CreateScenario();

		Assert.False(chest.TryOpen(player, out string message));
		Assert.Contains("locked", message);
		Assert.True(chest.IsLocked);
		Assert.Same(treasure, chest.ContainedTreasure);
		Assert.Null(hall.FindItem("Treasure"));
	}

	[Fact]
	public void Open_WithIronKeyOrLookalike_Fails()
	{
		var (_, chest, realKey, _, _) = CreateScenario();
		Room elsewhere = new Room("Elsewhere", "A lit room.");
		Item ironKey = new Item("Iron Key", "An iron key.");
		Item lookalike = new Item("Chest Key", "A lookalike.");
		elsewhere.PlaceItem(ironKey);
		elsewhere.PlaceItem(lookalike);
		Player player = new Player(elsewhere);
		Assert.True(player.TryTake("Iron Key", out _));
		Assert.True(player.TryTake("Chest Key", out _));

		Assert.Same(lookalike, player.FindItem("Chest Key"));
		Assert.NotSame(realKey, lookalike);
		Assert.False(chest.TryOpen(player, out _));
		Assert.True(chest.IsLocked);
	}

	[Fact]
	public void Open_WithCompatibleKey_ReleasesSameTreasureOnceAndKeepsKey()
	{
		var (hall, chest, key, treasure, player) = CreateScenario();
		Assert.True(player.TryTake("Chest Key", out _));

		Assert.True(chest.TryOpen(player, out string message));
		Assert.Contains("The Treasure is now in Inner Hall.", message);
		Assert.True(chest.IsOpen);
		Assert.False(chest.IsLocked);
		Assert.Null(chest.ContainedTreasure);
		Assert.Same(treasure, hall.FindItem("Treasure"));
		Assert.Same(key, Assert.Single(player.Inventory));

		Assert.False(chest.TryOpen(player, out string again));
		Assert.Contains("already open", again);
		Assert.Single(hall.Items);
	}

	[Fact]
	public void TakeTreasure_TransfersTheSameReferenceToInventory()
	{
		var (hall, chest, _, treasure, player) = CreateScenario();
		player.TryTake("Chest Key", out _);
		chest.TryOpen(player, out _);

		Assert.True(player.TryTake("Treasure", out _));
		Assert.True(player.Carries(treasure));
		Assert.Empty(hall.Items);
		Assert.Same(chest, hall.Chest);
	}

	[Fact]
	public void PlaceChest_RejectsASecondChestAndNulls()
	{
		var (hall, _, key, treasure, _) = CreateScenario();

		Assert.Throws<InvalidOperationException>(() => hall.PlaceChest(new TreasureChest("Other", key, treasure)));
		Assert.Throws<ArgumentNullException>(() => hall.PlaceChest(null!));
		Assert.Throws<ArgumentNullException>(() => new TreasureChest("Chest", null!, treasure));
		Assert.Throws<ArgumentNullException>(() => new TreasureChest("Chest", key, null!));
	}

	[Fact]
	public void FindOpenable_ReturnsDoorsAndChestsThroughOneInterface()
	{
		var (hall, chest, key, _, _) = CreateScenario();
		Room next = new Room("Next", "Next room.");
		hall.Connect(EAST, next);
		Door door = new Door("Oak Door");
		hall.AttachDoor(EAST, door);

		IOpenable? foundDoor = hall.FindOpenable("oak door");
		IOpenable? foundChest = hall.FindOpenable("TREASURE CHEST");

		Assert.Same(door, foundDoor);
		Assert.Same(chest, foundChest);
		Assert.Null(hall.FindOpenable("Missing"));
		Assert.NotNull(key);
	}

	[Fact]
	public void Carries_UsesReferenceIdentityNotNames()
	{
		var (hall, _, _, _, player) = CreateScenario();
		Item same = new Item("Chest Key", "Another key.");
		hall.PlaceItem(same);

		Assert.True(player.TryTake("Chest Key", out _));
		Assert.False(player.Carries(same));
	}
}
