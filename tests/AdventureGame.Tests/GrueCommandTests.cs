namespace AdventureGame.Tests;

[CollectionDefinition("Console I/O", DisableParallelization = true)]
public class ConsoleIoCollection
{
}

[Collection("Console I/O")]
public class GrueCommandTests
{
	private static string Play(params string[] commands)
	{
		TextReader originalInput = Console.In;
		TextWriter originalOutput = Console.Out;
		using StringReader input = new StringReader(string.Join(Environment.NewLine, commands));
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetIn(input);
			Console.SetOut(output);
			Program.Main();
		}
		finally
		{
			Console.SetIn(originalInput);
			Console.SetOut(originalOutput);
		}

		return output.ToString();
	}

	[Fact]
	public void Grue_InterceptsUnsafeAttemptsButAllowsMalformedInputAndRetreat()
	{
		string fatalMove = Play("GO EAST", "GO NORTH", "GO UP", "QUIT");
		Assert.Contains("A Grue devours you. You have been defeated.", fatalMove);
		Assert.DoesNotContain("Unknown direction UP.", fatalMove);
		Assert.DoesNotContain("You leave the dungeon.", fatalMove);

		string safeRetreat = Play("GO EAST", "GO NORTH", "LOOK EXTRA", "GO SOUTH", "QUIT");
		Assert.Contains("LOOK takes no arguments.", safeRetreat);
		Assert.Contains("You move SOUTH to Gallery.", safeRetreat);
		Assert.DoesNotContain("A Grue devours you.", safeRetreat);
		Assert.Contains("You leave the dungeon.", safeRetreat);

		string fatalTake = Play("GO EAST", "GO NORTH", "TAKE BRASS TOKEN", "QUIT");
		Assert.Contains("A Grue devours you. You have been defeated.", fatalTake);
		Assert.DoesNotContain("You take the Brass Token.", fatalTake);
		Assert.DoesNotContain("You leave the dungeon.", fatalTake);
	}

	[Fact]
	public void InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects()
	{
		string move = Play("GO EAST", "GO NORTH", "GO UP", "QUIT");
		Assert.Contains("You rush blindly ahead", move);
		Assert.DoesNotContain("Unknown direction UP.", move);
		Assert.DoesNotContain("You leave the dungeon.", move);

		string inventory = Play("GO EAST", "GO NORTH", "INVENTORY", "QUIT");
		Assert.Contains("You rummage through your belongings", inventory);
		Assert.DoesNotContain("Inventory:", inventory);

		string take = Play("GO EAST", "GO NORTH", "TAKE BRASS TOKEN", "QUIT");
		Assert.Contains("You reach into the blackness.", take);
		Assert.DoesNotContain("You take the Brass Token.", take);
	}

	[Fact]
	public void Lamp_ReactivationInArchive_RequiresLookForRoomRedisplay()
	{
		string noLook = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "USE LAMP", "USE LAMP", "QUIT");
		string withLook = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "USE LAMP", "USE LAMP", "LOOK", "QUIT");
		string on = "The Lamp is now on.";
		string archive = "Archive: An archive whose shelves hold dust-covered chronicles.";

		int firstOn = noLook.IndexOf(on, StringComparison.Ordinal);
		int firstArchive = noLook.IndexOf(archive, StringComparison.Ordinal);
		int off = noLook.IndexOf("The Lamp is now off.", StringComparison.Ordinal);
		int darkness = noLook.IndexOf("The room falls dark.", StringComparison.Ordinal);
		int secondOn = noLook.IndexOf(on, firstOn + on.Length, StringComparison.Ordinal);
		Assert.True(firstOn >= 0 && firstArchive > firstOn);
		Assert.True(off > firstArchive && darkness > off && secondOn > darkness);
		Assert.Equal(-1, noLook.IndexOf(archive, firstArchive + archive.Length, StringComparison.Ordinal));
		int withLookFirst = withLook.IndexOf(archive, StringComparison.Ordinal);
		Assert.True(withLook.IndexOf(archive, withLookFirst + archive.Length, StringComparison.Ordinal) > withLook.IndexOf("The room falls dark.", StringComparison.Ordinal));
		Assert.DoesNotContain("A Grue devours you.", withLook);
		Assert.Contains("You leave the dungeon.", withLook);
	}

	[Fact]
	public void DroppedActiveLamp_PreservesLightAndPermitsTakeButNotUncarriedUse()
	{
		string take = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "DROP LAMP", "LOOK", "TAKE LAMP", "QUIT");
		int drop = take.IndexOf("You drop the Lamp.", StringComparison.Ordinal);
		Assert.True(drop >= 0);
		string afterDrop = take.Substring(drop);
		Assert.Contains("Items: Brass Token, Iron Key, Lamp", afterDrop);
		Assert.Contains("You take the Lamp.", afterDrop);
		Assert.DoesNotContain("The room falls dark.", afterDrop);
		Assert.DoesNotContain("A Grue devours you.", afterDrop);
		Assert.Contains("You leave the dungeon.", take);

		string use = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "DROP LAMP", "USE LAMP", "QUIT");
		Assert.Contains("You are not carrying LAMP.", use);
		Assert.DoesNotContain("A Grue devours you.", use);
	}

	[Fact]
	public void Use_UncarriedOrAbsentTargetInDarknessIsFatalButMissingArgumentIsNot()
	{
		string uncarried = Play("GO EAST", "GO NORTH", "USE OLD COIN", "QUIT");
		Assert.Contains("A Grue devours you.", uncarried);
		Assert.DoesNotContain("You are not carrying OLD COIN.", uncarried);
		Assert.DoesNotContain("You leave the dungeon.", uncarried);

		string absent = Play("GO EAST", "GO NORTH", "USE MICROPHONE", "QUIT");
		Assert.Contains("A Grue devours you.", absent);
		Assert.DoesNotContain("You are not carrying MICROPHONE.", absent);
		Assert.DoesNotContain("You leave the dungeon.", absent);

		string malformed = Play("GO EAST", "GO NORTH", "USE", "GO SOUTH", "QUIT");
		Assert.Contains("Use USE <object> [ON <target>].", malformed);
		Assert.Contains("You move SOUTH to Gallery.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
		Assert.Contains("You leave the dungeon.", malformed);
	}

	[Fact]
	public void Lamp_SafeRetreatAfterSwitchOffInArchive()
	{
		string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "USE LAMP", "GO SOUTH", "QUIT");
		int off = output.IndexOf("The Lamp is now off.", StringComparison.Ordinal);
		int darkness = output.IndexOf("The room falls dark.", StringComparison.Ordinal);
		int retreat = output.IndexOf("You move SOUTH to Gallery.", StringComparison.Ordinal);

		Assert.True(off >= 0);
		Assert.True(darkness > off);
		Assert.True(retreat > darkness);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void Lamp_ActiveDropAndRetreatRemainSafe()
	{
		string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "DROP LAMP", "GO SOUTH", "QUIT");
		int drop = output.IndexOf("You drop the Lamp.", StringComparison.Ordinal);
		int retreat = output.IndexOf("You move SOUTH to Gallery.", StringComparison.Ordinal);
		Assert.True(drop >= 0 && retreat > drop);
		Assert.DoesNotContain("The room falls dark.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void DoorAndKey_FullPathFromEntranceToStorage()
	{
		string output = Play(
			"GO EAST", "GO EAST", "OPEN IRON DOOR", "TAKE LAMP", "USE LAMP", "GO NORTH",
			"TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "INVENTORY", "GO EAST", "GO WEST", "OPEN IRON DOOR", "QUIT");

		Assert.Contains("The Iron Door is closed. You cannot pass.", output);
		Assert.Contains("The Iron Door is locked. You need its key.", output);
		Assert.Contains("You take the Iron Key.", output);
		Assert.Contains("You unlock and open the Iron Door.", output);
		Assert.Contains("You move EAST to Storage.", output);
		Assert.Contains("The Iron Door is already open.", output);
		Assert.Contains("  - Iron Key:", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void OpenInUnlitArchive_IsInterruptedByGrueBeforeDoorLookup()
	{
		string output = Play("GO EAST", "GO NORTH", "OPEN IRON DOOR", "QUIT");
		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("There is no IRON DOOR to open", output);

		string malformed = Play("GO EAST", "GO NORTH", "OPEN", "GO SOUTH", "QUIT");
		Assert.Contains("Use OPEN followed by an object name.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
	}

	[Fact]
	public void Lever_FullPathFromEntranceToWorkshopAndBack()
	{
		string output = Play(
			"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR",
			"GO EAST", "GO NORTH", "INTERACT LEVER", "LOOK", "GO NORTH", "GO SOUTH", "INTERACT LEVER", "QUIT");

		Assert.Contains("There is no exit NORTH from Storage.", output);
		Assert.Contains("Mechanism: Lever (inactive)", output);
		Assert.Contains("You pull the Lever. A new passage opens to the NORTH.", output);
		Assert.Contains("Mechanism: Lever (activated)", output);
		Assert.Contains("You move NORTH to Workshop.", output);
		Assert.Contains("You move SOUTH to Storage.", output);
		Assert.Contains("The Lever has already opened the passage.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}

	[Fact]
	public void InteractInUnlitArchive_IsInterruptedByGrue_AndMalformedIsSafe()
	{
		string fatal = Play("GO EAST", "GO NORTH", "INTERACT LEVER", "QUIT");
		Assert.Contains("A Grue devours you.", fatal);
		Assert.DoesNotContain("You cannot interact with LEVER here.", fatal);

		string malformed = Play("GO EAST", "GO NORTH", "INTERACT", "GO SOUTH", "QUIT");
		Assert.Contains("Use INTERACT followed by an object name.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
	}

	private static readonly string[] ToWorkshop =
	{
		"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR",
		"GO EAST", "INTERACT LEVER", "GO NORTH"
	};

	[Fact]
	public void Goblin_FirstAttemptWoundsAndSecondEndsTheGame()
	{
		string output = Play(ToWorkshop.Concat(new[] { "LOOK", "GO EAST", "GO SOUTH", "GO NORTH", "GO EAST", "QUIT" }).ToArray());

		Assert.Contains("Creature: Goblin", output);
		Assert.Contains("The Goblin blocks your path and strikes you. You are Wounded.", output);
		Assert.Contains("You remain in Workshop.", output);
		Assert.Contains("You move SOUTH to Storage.", output);
		Assert.Contains("The Goblin attacks again. You have been defeated.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	[Fact]
	public void Goblin_EnteringWorkshopAndLookingDoNotAttack()
	{
		string output = Play(ToWorkshop.Concat(new[] { "LOOK", "INVENTORY", "QUIT" }).ToArray());

		Assert.DoesNotContain("Wounded", output);
		Assert.DoesNotContain("defeated", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void Items_WoundPotionWeaponAndPassTheGoblin()
	{
		string[] toStorage =
		{
			"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "GO EAST"
		};
		string[] rest =
		{
			"TAKE WEAPON", "INTERACT LEVER", "GO NORTH", "GO EAST", "TAKE POTION", "USE POTION",
			"USE WEAPON ON GOBLIN", "GO EAST", "QUIT"
		};

		string output = Play(toStorage.Concat(rest).ToArray());

		Assert.Contains("You take the Weapon.", output);
		Assert.Contains("You are Wounded.", output);
		Assert.Contains("You drink the Potion and recover. You are Healthy.", output);
		Assert.Contains("You strike the Goblin with the Weapon. The Goblin is defeated.", output);
		Assert.Contains("You move EAST to Inner Hall.", output);
		Assert.DoesNotContain("attacks again", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void TargetedUseInDarkness_IsFatalButMalformedUseIsSafe()
	{
		string targeted = Play("GO EAST", "TAKE LAMP", "GO NORTH", "USE LAMP ON GOBLIN", "QUIT");
		Assert.Contains("A Grue devours you.", targeted);

		string malformed = Play("GO EAST", "GO NORTH", "USE WEAPON ON", "GO SOUTH", "QUIT");
		Assert.Contains("Use USE <object> [ON <target>].", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
	}

	private static readonly string[] ToInnerHall =
	{
		"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "GO EAST",
		"TAKE WEAPON", "INTERACT LEVER", "GO NORTH", "GO EAST", "TAKE POTION", "USE POTION",
		"USE WEAPON ON GOBLIN", "GO EAST"
	};

	[Fact]
	public void Victory_FullWinningRouteEndsOnlyWhenTreasureIsTaken()
	{
		string[] finish =
		{
			"OPEN TREASURE CHEST", "TAKE TREASURE", "TAKE CHEST KEY", "OPEN TREASURE CHEST", "LOOK",
			"TAKE TREASURE", "QUIT"
		};

		string output = Play(ToInnerHall.Concat(finish).ToArray());

		Assert.Contains("Container: Treasure Chest (locked)", output);
		Assert.Contains("The Treasure Chest is locked. You need its key.", output);
		Assert.Contains("There is no TREASURE in Inner Hall.", output);
		Assert.Contains("You unlock and open the Treasure Chest. The Treasure is now in Inner Hall.", output);
		Assert.Contains("Container: Treasure Chest (open)", output);
		Assert.Contains("You take the Treasure.", output);
		Assert.Contains("You recovered the Treasure. Victory!", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}

	[Fact]
	public void Victory_OpeningTheChestAloneDoesNotEndTheGame()
	{
		string[] finish = { "TAKE CHEST KEY", "OPEN TREASURE CHEST", "QUIT" };

		string output = Play(ToInnerHall.Concat(finish).ToArray());

		Assert.DoesNotContain("Victory!", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void OpenChestInDarkness_IsInterruptedByTheGrue()
	{
		string output = Play("GO EAST", "GO NORTH", "OPEN TREASURE CHEST", "QUIT");

		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("Victory!", output);
	}

	[Fact]
	public void DarkArchive_ExitOtherThanTheEntryRouteIsFatalBeforeMovement()
	{
		string dark = Play("GO EAST", "GO NORTH", "GO NORTH", "QUIT");

		Assert.Contains("A Grue devours you.", dark);
		Assert.DoesNotContain("You move NORTH to Cellar.", dark);
		Assert.DoesNotContain("You leave the dungeon.", dark);

		string lit = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "GO NORTH", "GO SOUTH", "GO SOUTH", "QUIT");

		Assert.Contains("You move NORTH to Cellar.", lit);
		Assert.DoesNotContain("A Grue devours you.", lit);
		Assert.Contains("You leave the dungeon.", lit);
	}

	[Fact]
	public void DroppedSwitchedOffLamp_TakeAndUseInUnlitDarknessAreFatal()
	{
		string[] setup = { "GO EAST", "TAKE LAMP", "TAKE SPARE LAMP", "USE LAMP", "GO NORTH", "DROP SPARE LAMP", "USE LAMP" };

		string take = Play(setup.Concat(new[] { "TAKE SPARE LAMP", "QUIT" }).ToArray());
		string afterTake = take.Substring(take.IndexOf("The room falls dark.", StringComparison.Ordinal));
		Assert.Contains("A Grue devours you.", afterTake);
		Assert.DoesNotContain("You take", afterTake);
		Assert.DoesNotContain("You leave the dungeon.", take);

		string use = Play(setup.Concat(new[] { "USE SPARE LAMP", "QUIT" }).ToArray());
		string afterUse = use.Substring(use.IndexOf("The room falls dark.", StringComparison.Ordinal));
		Assert.Contains("A Grue devours you.", afterUse);
		Assert.DoesNotContain("not carrying", afterUse);
		Assert.DoesNotContain("You leave the dungeon.", use);
	}

	[Fact]
	public void UnknownVerbInDarkness_IsRejectedAndRetreatStillWorks()
	{
		string output = Play("GO EAST", "GO NORTH", "FLY NORTH", "GO SOUTH", "QUIT");
		Assert.Contains("Unknown command. Use GO <direction>", output);
		Assert.Contains("You move SOUTH to Gallery.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}
}
