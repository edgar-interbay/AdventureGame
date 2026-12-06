using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class GoblinTests
{
	private static (Room Workshop, Room Hall, Room Storage, Goblin Goblin, Player Player) CreateScenario()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		storage.Connect(NORTH, workshop);
		workshop.Connect(EAST, hall);
		Goblin goblin = new Goblin("Goblin", EAST);
		workshop.PlaceGoblin(goblin);
		Player player = new Player(storage);
		Assert.True(player.TryMove(NORTH, out _));
		return (workshop, hall, storage, goblin, player);
	}

	[Fact]
	public void NewPlayer_IsHealthyAndNotDefeated()
	{
		Player player = new Player(new Room("Hall", "A hall."));

		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.IsDefeated);
	}

	[Fact]
	public void FirstGuardedAttempt_WoundsPlayerWithoutMovingOrChangingReturnDirection()
	{
		var (workshop, hall, _, _, player) = CreateScenario();

		bool moved = player.TryMove(EAST, out string message, out bool fatal);

		Assert.False(moved);
		Assert.False(fatal);
		Assert.Contains("You are Wounded.", message);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(SOUTH, player.ReturnDirection);
		Assert.Same(hall, workshop.GetNeighbor(EAST));
	}

	[Fact]
	public void SecondGuardedAttempt_DefeatsPlayerWithoutMoving()
	{
		var (workshop, _, _, _, player) = CreateScenario();
		player.TryMove(EAST, out _);

		bool moved = player.TryMove(EAST, out string message, out bool fatal);

		Assert.False(moved);
		Assert.True(fatal);
		Assert.Contains("You have been defeated.", message);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
	}

	[Fact]
	public void WoundedPlayer_CanStillUseUnguardedExit()
	{
		var (_, _, storage, _, player) = CreateScenario();
		player.TryMove(EAST, out _);

		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
	}

	[Fact]
	public void GuardsOnlyTheDesignatedExit_AndUnplacedGoblinCannotAttack()
	{
		var (workshop, _, _, goblin, player) = CreateScenario();
		Goblin stray = new Goblin("Stray", EAST);

		Assert.False(goblin.TryBlockPassage(player, SOUTH, out _));
		Assert.False(stray.TryBlockPassage(player, EAST, out _));
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Same(goblin, workshop.FindGuard(EAST));
		Assert.Null(workshop.FindGuard(SOUTH));
	}

	[Fact]
	public void PlaceGoblin_RejectsInvalidPlacements()
	{
		var (workshop, _, _, goblin, _) = CreateScenario();
		Room island = new Room("Island", "No exits.");

		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(new Goblin("Other", EAST)));
		Assert.Throws<InvalidOperationException>(() => island.PlaceGoblin(new Goblin("Lost", NORTH)));
		Assert.Throws<ArgumentException>(() => new Goblin("Bad", "UP"));
		Assert.Single(workshop.Goblins);
	}

	[Fact]
	public void Defeat_SetsTerminalHealth()
	{
		Player player = new Player(new Room("Hall", "A hall."));

		player.Defeat();

		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
	}
}
