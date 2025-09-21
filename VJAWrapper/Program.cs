using System.ComponentModel;
using System.Dynamic;
using Spectre.Console;
using Spectre.Console.Cli;

namespace VjaWrapper;

static class Program
{
	static int Main(string[] args)
	{
		var app = new CommandApp();

		app.Configure(config =>
		{
			config.AddCommand<TestCommand>("test");
			config.AddCommand<AddCommand>("add");
			// config.AddBranch<AddSettings>(
			// "uwu", add => { add.AddCommand<AddPackageCommand>("package"); });
			// config.AddBranch<TestCommand.Settings>("test", add => { add.AddCommand<TestCommand>(); });
		});

		try
		{
			return app.Run(args);
		}
		catch (Exception ex)
		{
			AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
			return -99;
		}
		// string name  = Data.GetProjectName("ChORes");
		// string label = Data.GetProjectLabel("ChORes");
		// string status = Data.GetStatus("in-progrEss");
		//
		// Console.WriteLine("I love patatas\n\n");
		// Console.WriteLine(name);
		// Console.WriteLine(label);
		// Console.WriteLine(status);
	}
}

public class TestCommand : Command<TestCommand.Settings>
{
	public class Settings : CommandSettings
	{
		[Description("This is a test command. I'm tired. I don't know how this works. LMFAO.")]
		[CommandArgument(0, "[test]")]
		public string Project { get; set; }

		[Description("Whether to say \"WOW\"")]
		[CommandOption("-w|--wow")]
		public bool Wow { get; set; }

		[Description("Whether to say \"SUgOi DesU NE\"")]
		[CommandOption("-s|--sugoi|--sug")]
		public bool Sugoi { get; set; }
	}

	public override int Execute(CommandContext context, Settings settings)
	{
		AnsiConsole.Write(new FigletText("I am testing desu"));
		AnsiConsole.WriteLine();
		if (settings.Wow)
		{
			AnsiConsole.Write(new FigletText("WoOoOoOW"));
			AnsiConsole.WriteLine();
		}

		if (settings.Sugoi)
		{
			AnsiConsole.Write(new FigletText("SuGOi DesU Ne"));
			AnsiConsole.WriteLine();
		}

		return 0;
	}
}