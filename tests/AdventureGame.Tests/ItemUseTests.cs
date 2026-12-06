using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class ItemUseTests
{
	private static (Room Workshop, Room Hall, Goblin Goblin, Player Player) CreateWorkshop()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect(EAST, hall);
		Goblin goblin = new Goblin("Goblin", EAST);
		workshop.PlaceGoblin(goblin);
		return (workshop, hall, goblin, new Player(workshop));
	}

	private static Player Carry(Player player, params Item[] items)
	{
		foreach (Item item in items)
		{
			player.CurrentRoom.PlaceItem(item);
			Assert.True(player.TryTake(item.Name, out _));
		}

		return player;
	}

	[Fact]
	public void Item_DefaultTryUse_IsUnsupportedAndChangesNothing()
	{
		var (_, _, _, player) = CreateWorkshop();
		Item coin = new Item("Old Coin", "A coin.");
		Carry(player, coin);

		Assert.False(coin.TryUse(player, null, out string message));
		Assert.Equal("You cannot use the Old Coin.", message);
		Assert.Same(coin, Assert.Single(player.Inventory));
	}

	[Fact]
	public void VirtualDispatch_SelectsOverrideThroughItemReference()
	{
		var (_, _, _, player) = CreateWorkshop();
		Item lamp = new Lamp("Lamp", "A lamp.");
		Item potion = new Potion("Potion", "A potion.");
		Item weapon = new Weapon("Weapon", "A sword.");
		Carry(player, lamp, potion, weapon);

		Assert.True(lamp.TryUse(player, null, out string lampMessage));
		Assert.Equal("The Lamp is now on.", lampMessage);
		Assert.False(potion.TryUse(player, null, out string potionMessage));
		Assert.Contains("not needed", potionMessage);
		Assert.False(weapon.TryUse(player, null, out string weaponMessage));
		Assert.Contains("Specify a Goblin", weaponMessage);
	}

	[Fact]
	public void Potion_HealsWoundedPlayerAndIsConsumed()
	{
		var (_, _, _, player) = CreateWorkshop();
		Potion potion = new Potion("Potion", "A potion.");
		Carry(player, potion);
		player.ReceiveGoblinAttack();

		Assert.True(potion.TryUse(player, null, out string message));
		Assert.Contains("You are Healthy.", message);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Empty(player.Inventory);
		Assert.False(potion.TryUse(player, null, out _));
	}

	[Fact]
	public void Potion_WhenHealthyIsKeptAndRejectsTargets()
	{
		var (_, _, _, player) = CreateWorkshop();
		Potion potion = new Potion("Potion", "A potion.");
		Carry(player, potion);

		Assert.False(potion.TryUse(player, null, out string message));
		Assert.Contains("not needed", message);
		Assert.Same(potion, Assert.Single(player.Inventory));

		player.ReceiveGoblinAttack();
		Assert.False(potion.TryUse(player, "GOBLIN", out string targeted));
		Assert.Contains("does not accept a target", targeted);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Same(potion, Assert.Single(player.Inventory));
	}

	[Fact]
	public void Potion_NotCarriedCannotHeal()
	{
		var (_, _, _, player) = CreateWorkshop();
		Potion potion = new Potion("Potion", "A potion.");
		player.ReceiveGoblinAttack();

		Assert.False(player.TryRecoverWithPotion(potion, out string message));
		Assert.Contains("must carry", message);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
	}

	[Fact]
	public void Weapon_DefeatsNamedGoblinAndUnblocksExit()
	{
		var (workshop, hall, goblin, player) = CreateWorkshop();
		Weapon weapon = new Weapon("Weapon", "A sword.");
		Carry(player, weapon);

		Assert.True(weapon.TryUse(player, "goblin", out string message));
		Assert.Contains("The Goblin is defeated.", message);
		Assert.Empty(workshop.Goblins);
		Assert.Null(workshop.FindGuard(EAST));
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Same(weapon, Assert.Single(player.Inventory));

		Assert.True(player.TryMove(EAST, out _));
		Assert.Same(hall, player.CurrentRoom);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(goblin.TryBlockPassage(player, EAST, out _));
	}

	[Fact]
	public void Weapon_WithoutOrWithWrongTargetChangesNothing()
	{
		var (workshop, _, goblin, player) = CreateWorkshop();
		Weapon weapon = new Weapon("Weapon", "A sword.");
		Carry(player, weapon);

		Assert.False(weapon.TryUse(player, null, out _));
		Assert.False(weapon.TryUse(player, "DRAGON", out string message));
		Assert.Contains("Nothing happens", message);
		Assert.Same(goblin, Assert.Single(workshop.Goblins));
	}

	[Fact]
	public void Weapon_InRoomWithoutGoblinChangesNothing()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Player player = new Player(storage);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		Carry(player, weapon);

		Assert.False(weapon.TryUse(player, "GOBLIN", out _));
		Assert.Same(weapon, Assert.Single(player.Inventory));
	}

	[Theory]
	[InlineData("LAMP", "LAMP", null)]
	[InlineData("WEAPON ON GOBLIN", "WEAPON", "GOBLIN")]
	[InlineData("OLD COIN ON BIG GOBLIN", "OLD COIN", "BIG GOBLIN")]
	public void TryParseArguments_AcceptsWellFormedUse(string input, string item, string? target)
	{
		Assert.True(UseCommand.TryParseArguments(input, out string itemName, out string? targetName));
		Assert.Equal(item, itemName);
		Assert.Equal(target, targetName);
	}

	[Theory]
	[InlineData("")]
	[InlineData("ON GOBLIN")]
	[InlineData("WEAPON ON")]
	[InlineData("WEAPON ON GOBLIN ON ORC")]
	public void TryParseArguments_RejectsMalformedUse(string input)
	{
		Assert.False(UseCommand.TryParseArguments(input, out _, out _));
	}

	[Fact]
	public void TryParseArguments_DoesNotTreatPotionAsSeparator()
	{
		Assert.True(UseCommand.TryParseArguments("POTION", out string itemName, out string? targetName));
		Assert.Equal("POTION", itemName);
		Assert.Null(targetName);
	}
}
