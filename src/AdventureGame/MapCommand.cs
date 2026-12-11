using System.Text;

namespace AdventureGame;

public class MapCommand : ICommand
{
	private const int CellWidth = 14;

	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = $"{Verb} takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Console.Write(Render(player.CurrentRoom));
	}

	public string DescribeInterruptedAttempt()
	{
		return "You fumble for a map in the dark. Something finds you first.";
	}

	public static string Render(Room current)
	{
		Dictionary<Room, (int X, int Y)> positions = Layout(current);
		Dictionary<(int X, int Y), Room> grid = positions.ToDictionary(pair => pair.Value, pair => pair.Key);

		int minX = positions.Values.Min(p => p.X);
		int maxX = positions.Values.Max(p => p.X);
		int minY = positions.Values.Min(p => p.Y);
		int maxY = positions.Values.Max(p => p.Y);

		StringBuilder text = new StringBuilder();
		text.AppendLine("Map (@ = you are here):");

		for (int y = minY; y <= maxY; y++)
		{
			StringBuilder row = new StringBuilder();
			StringBuilder links = new StringBuilder();

			for (int x = minX; x <= maxX; x++)
			{
				grid.TryGetValue((x, y), out Room? room);
				row.Append(Cell(room, current));

				grid.TryGetValue((x + 1, y), out Room? east);
				row.Append(room is not null && east is not null ? HorizontalLink(room, east) : "   ");

				grid.TryGetValue((x, y + 1), out Room? south);
				links.Append(room is not null && south is not null ? VerticalLink(room, south) : new string(' ', CellWidth));
				links.Append("   ");
			}

			text.AppendLine(row.ToString().TrimEnd());

			if (y < maxY)
			{
				text.AppendLine(links.ToString().TrimEnd());
			}
		}

		text.AppendLine("Legend: --- passage, =D= closed door, -O- open door");
		return text.ToString();
	}

	private static Dictionary<Room, (int X, int Y)> Layout(Room start)
	{
		Dictionary<Room, (int X, int Y)> positions = new Dictionary<Room, (int X, int Y)> { [start] = (0, 0) };
		HashSet<(int X, int Y)> used = new HashSet<(int X, int Y)> { (0, 0) };
		Queue<Room> queue = new Queue<Room>();
		queue.Enqueue(start);

		while (queue.Count > 0)
		{
			Room room = queue.Dequeue();
			(int x, int y) = positions[room];

			foreach ((string direction, int dx, int dy) in new[]
			{
				(Room.NORTH, 0, -1), (Room.SOUTH, 0, 1), (Room.EAST, 1, 0), (Room.WEST, -1, 0)
			})
			{
				Room? neighbor = room.GetNeighbor(direction);

				if (neighbor is null || positions.ContainsKey(neighbor) || used.Contains((x + dx, y + dy)))
				{
					continue;
				}

				positions[neighbor] = (x + dx, y + dy);
				used.Add((x + dx, y + dy));
				queue.Enqueue(neighbor);
			}
		}

		return positions;
	}

	private static string Cell(Room? room, Room current)
	{
		if (room is null)
		{
			return new string(' ', CellWidth);
		}

		string label = $"[{(ReferenceEquals(room, current) ? "@" : "")}{room.Name}]";
		return label.PadRight(CellWidth);
	}

	private static string HorizontalLink(Room west, Room east)
	{
		if (!ReferenceEquals(west.GetNeighbor(Room.EAST), east))
		{
			return "   ";
		}

		Door? door = west.GetDoor(Room.EAST);
		return door is null ? "---" : door.IsOpen ? "-O-" : "=D=";
	}

	private static string VerticalLink(Room north, Room south)
	{
		if (!ReferenceEquals(north.GetNeighbor(Room.SOUTH), south))
		{
			return new string(' ', CellWidth);
		}

		Door? door = north.GetDoor(Room.SOUTH);
		string mark = door is null ? "|" : door.IsOpen ? "O" : "D";
		return mark.PadRight(CellWidth);
	}
}
