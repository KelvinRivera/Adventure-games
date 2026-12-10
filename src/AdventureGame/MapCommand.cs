using static AdventureGame.Room;

namespace AdventureGame;

public class MapCommand : ICommand
{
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
		Console.WriteLine(BuildMap(player));
	}

	public static string BuildMap(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);

		List<string> lines = new List<string> { "Dungeon Map (explored rooms, * = you are here):" };

		foreach (Room room in player.ExploredRooms)
		{
			string marker = ReferenceEquals(room, player.CurrentRoom) ? "*" : " ";
			lines.Add($"{marker} {room.Name}");

			foreach (string direction in new[] { NORTH, SOUTH, EAST, WEST })
			{
				Room? neighbor = room.GetNeighbor(direction);
				if (neighbor is null)
				{
					continue;
				}

				string destination = player.ExploredRooms.Contains(neighbor) ? neighbor.Name : "(unexplored)";
				string line = $"    {direction,-5} -> {destination}";

				Door? door = room.GetDoor(direction);
				if (door is not null)
				{
					string state = door.IsOpen ? "open" : door.IsLocked ? "locked" : "closed";
					line += $" [{door.Name}: {state}]";
				}

				lines.Add(line);
			}
		}

		return string.Join(Environment.NewLine, lines);
	}

	public string DescribeInterruptedAttempt()
	{
		return "You unfold your map in the pitch dark. Something else reads you first.";
	}
}
