namespace VjaWrapper;

internal static class ProjectData
{
	private static Dictionary<string, string> _projects = new()
	{
		{ "school", "🎓 School" },
		{ "ricing", "🎨 Ricing" },
		{ "android", "🤖 Android" },
		{ "linux", "🐧 Linux" },
		{ "workflows", "🧰 Workflows" },
		{ "studying", "🔍 Studying" },
		{ "windows", "🪟 Windows" },
		{ "intellectual", "📐 Intellectual" },
		{ "life", "👤 Life" },
		{ "housekeeping", "🧹 Housekeeping" },
		{ "chores", " Housekeeping" },
		{ "obligations", "📝 Obligations" },
		{ "tasks", "📝 Task Management" },
		{ "reminders", "🕰️ Reminders" },
		{ "tools", "🛠️ Tools ＆ Environment" },
		{ "planning", "🗺️ Planning ＆ Rituals" },
		{ "maintenance", "🔧 Maintenance" },
		{ "software", "📱 Software" },
		{ "programming", "💻 Programming" },
		{ "reading", "📖 Reading" },
		{ "physics", "🚀 Physics" },
		{ "mathematics", "🌀 Mathematics" },
		{ "reinforcement", "✏️ Reinforcement" },
		{ "routines", "🔁 Routines" },
		{ "music", "🎶 Music" },
		{ "hobbies", "🖌️ Hobbies" },
		{ "organization", "🗂️ Organization" },
		{ "media", "📺 Media" },
		{ "gaming", "🎮 Gaming" },
		{ "goals", "✨ Goals" },
		{ "motivations", "🌟 Motivations" },
		{ "self-care", "🧼 Self-Care" },
		{ "hygiene", "🧼 Self-Care" },
	};

	private static Dictionary<string, string> _labels = new()
	{
		{ "school", "🎓" },
		{ "ricing", "🎨" },
		{ "android", "🤖" },
		{ "linux", "🐧" },
		{ "workflows", "🧰" },
		{ "studying", "🔍" },
		{ "windows", "🪟" },
		{ "intellectual", "📐" },
		{ "life", "👤" },
		{ "housekeeping", "🧹" },
		{ "chores", "🧹" },
		{ "obligations", "📝" },
		{ "tasks", "📝" },
		{ "reminders", "🕰️" },
		{ "tools", "🛠️" },
		{ "planning", "🗺️" },
		{ "maintenance", "🔧" },
		{ "software", "📱" },
		{ "programming", "💻" },
		{ "reading", "📖" },
		{ "physics", "🚀" },
		{ "mathematics", "🌀" },
		{ "reinforcement", "✏️" },
		{ "routines", "🔁" },
		{ "music", "🎶" },
		{ "hobbies", "🖌️" },
		{ "organization", "🗂️" },
		{ "media", "📺" },
		{ "gaming", "🎮" },
		{ "goals", "✨" },
		{ "motivations", "🌟" },
		{ "self-care", "🧼" },
		{ "hygiene", "🧼" },
	};

	private static Dictionary<string, string> _specialCases = new()
	{
		{ "assignment", "🎓" },
		{ "requirement", "🎓" },
		{ "exam", "🎓" },
	};

	public static string GetProjectName(string input)
	{
		try
		{
			_projects.TryGetValue(input.ToLower(), out var result);
			return result ?? "";
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
			throw;
		}
	}

	public static string GetProjectLabel(string input)
	{
		try
		{
			_labels.TryGetValue(input.ToLower(), out var result);
			return result ?? "";
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
			throw;
		}
	}

	public static string GetSpecialCaseLabel(string input)
	{
		_specialCases.TryGetValue(input.ToLower(), out var result);
		if (String.IsNullOrWhiteSpace(result))
		{
			Exception e = new("The special case is not yet associated in the (hardcoded) databse. Check SpecialCases in the ProjectData distionaries.");
			throw e;
		}
		else
		{
			return result;
		}
	}
}