using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapAndPantryTests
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
	public void Map_ShowsRoomsAndMarksCurrentRoom()
	{
		Room entrance = new Room("Entrance", "Lit.");
		Room gallery = new Room("Gallery", "Lit.");
		Room archive = new Room("Archive", "Dark.", false);
		entrance.Connect(EAST, gallery);
		gallery.Connect(NORTH, archive);

		string map = MapCommand.Render(gallery);

		Assert.Contains("[Entrance]", map);
		Assert.Contains("[@Gallery]", map);
		Assert.Contains("[Archive]", map);
		Assert.DoesNotContain("[@Entrance]", map);
	}

	[Fact]
	public void Map_ShowsDoorState_AndPlacesNeighborsInTheirDirections()
	{
		Room west = new Room("West", "Lit.");
		Room east = new Room("East", "Lit.");
		west.Connect(EAST, east);
		Door door = new Door("Oak Door");
		west.AttachDoor(EAST, door);

		Assert.Contains("[@West]       =D=[East]", MapCommand.Render(west));

		door.TryOpen(new Player(west), out _);

		Assert.Contains("[@West]       -O-[East]", MapCommand.Render(west));
	}

	[Fact]
	public void MapCommand_FollowsTheInterface_AndRejectsArguments()
	{
		ICommand map = new MapCommand();

		Assert.Equal(ICommand.MAP, map.Verb);
		Assert.True(map.HasValidArguments(new[] { ICommand.MAP }, out _));
		Assert.False(map.HasValidArguments(new[] { ICommand.MAP, "NOW" }, out string message));
		Assert.Equal("MAP takes no arguments.", message);
	}

	[Fact]
	public void Map_InUnlitDarknessIsFatal_ButMalformedMapIsSafe()
	{
		string fatal = Play("GO EAST", "GO NORTH", "MAP", "QUIT");
		Assert.Contains("A Grue devours you.", fatal);
		Assert.DoesNotContain("Map (@", fatal);

		string malformed = Play("GO EAST", "GO NORTH", "MAP NOW", "GO SOUTH", "QUIT");
		Assert.Contains("MAP takes no arguments.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
	}

	[Fact]
	public void Map_InTheRealGame_ListsEveryRoomWithoutChangingState()
	{
		string output = Play("MAP", "MAP", "QUIT");

		Assert.Contains("[@Entrance]", output);
		Assert.Contains("[Gallery]", output);
		Assert.Contains("[Pantry]", output);
		Assert.Contains("[Storage]", output);
		Assert.Contains("[Archive]", output);
		Assert.DoesNotContain("[Workshop]", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void Map_DoesNotDrawLinksBetweenRoomsThatAreOnlyAdjacentOnTheGrid()
	{
		Room alpha = new Room("Alpha", "Lit.");
		Room beta = new Room("Beta", "Lit.");
		Room gamma = new Room("Gamma", "Lit.");
		Room delta = new Room("Delta", "Lit.");
		alpha.Connect(EAST, beta);
		alpha.Connect(NORTH, gamma);
		beta.Connect(NORTH, delta);

		string map = MapCommand.Render(alpha);
		string topRow = map.Split(Environment.NewLine).First(line => line.Contains("[Gamma]"));

		Assert.Contains("[Delta]", topRow);
		Assert.DoesNotContain("-", topRow);
	}

	[Fact]
	public void Pantry_UnlockedClosedDoorBlocksUntilOpenedWithoutAKey()
	{
		string output = Play("GO EAST", "GO SOUTH", "OPEN WOODEN DOOR", "GO SOUTH", "GO NORTH", "GO SOUTH", "INVENTORY", "QUIT");

		Assert.Contains("SOUTH door: Wooden Door (closed)", output);
		Assert.Contains("The Wooden Door is closed. You cannot pass.", output);
		Assert.Contains("You open the Wooden Door.", output);
		Assert.Contains("You move SOUTH to Pantry.", output);
		Assert.Contains("You move NORTH to Gallery.", output);
		Assert.Contains("Inventory: (empty)", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}
}
