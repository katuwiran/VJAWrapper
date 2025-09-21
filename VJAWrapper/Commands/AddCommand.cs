using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;

namespace VjaWrapper;

public class AddCommand : Command<AddCommand.Settings>
{
	public class Settings : CommandSettings
	{
		[Description("Title of the task to be added.")]
		[CommandArgument(0, "[TITLE]")]
		public string Title { get; set; }

		[Description("Domain of the task to be added.")]
		[CommandOption("-o|--domain")]
		public string Domain { get; set; }

		[Description("Status of the task to be added. Possible values: todo/doing/in-progress/on-hold/later")]
		[CommandOption("-s|--status")]
		public string? Status { get; set; }


		[Description("Priority of the task to be added. Ranges 1-5.")]
		[CommandOption("-p|--priorityy")]
		[DefaultValue("2")]
		public int Priority { get; set; }

		[Description(
			"Due date of the task to be added. " +
			"I'll let handling this be a problem for Vikunja. Caveat emptor.")]
		[CommandOption("-d|--due|--due-date")]
		public string? DueDate { get; set; }

		[Description("Start date of the task to be added. ")]
		[CommandOption("--start")]
		public string? StartDate { get; set; }

		[Description("End date of the task to be added. ")]
		[CommandOption("--end")]
		public string? EndDate { get; set; }

		[Description("Description of the task to be added.")]
		[CommandOption("-n|--description")]
		public string? Description { get; set; }

		[Description("Miscellaneous VJA commands I'm too lazy to care about.")]
		[CommandOption("-m|--misc")]
		public string? Miscellaneous { get; set; }
	}

	public override int Execute(CommandContext context, Settings settings)
	{
		ShowInput(settings);
		string title         = "";
		string domain        = "";
		string domainLabel   = "";
		string status        = "";
		string description   = "";
		string dueDate       = settings.DueDate;
		string startDate     = settings.StartDate;
		string endDate       = settings.EndDate;
		int    priority      = settings.Priority;
		string miscellaneous = settings.Miscellaneous;


		if (!String.IsNullOrEmpty(settings.Title))
		{
			title = settings.Title;
		}

		if (!String.IsNullOrEmpty(settings.Domain))
		{
			domain      = ValidateDomain(settings.Domain);
			domainLabel = ProjectData.GetProjectLabel(settings.Domain);
			// for testing			
			// AnsiConsole.WriteLine();
			// AnsiConsole.WriteLine($"The current domain is: {ValidateDomain(settings.Domain)}");
		}

		if (!String.IsNullOrEmpty(settings.Status))
		{
			status = ValidateStatus(settings.Status);
			// AnsiConsole.WriteLine();
		}

		if (!String.IsNullOrEmpty(settings.Description))
		{
			description = settings.Description;
		}

		VjaProcess vjaProcess =
			new(title, domain, domainLabel, status, priority, dueDate, startDate, endDate, description,
			    miscellaneous);

		return 0;
	}

	private void ShowInput(AddCommand.Settings settings)
	{
		if (String.IsNullOrEmpty(settings.Title))
		{
			Exception e = new("Title is missing");
			throw e;
		}

		// AnsiConsole.Write(new FigletText("Adding Task"));

		AnsiConsole.WriteLine("Your input is:");
		AnsiConsole.WriteLine();

		// AnsiConsole.Write(@$"vjawrapper add ""[green]{new Markup($"[red]{settings.Title}[/]")}[/]""");
		AnsiConsole.Write(new Markup(@$"vjawrapper [yellow]add[/] ""[green]{settings.Title}[/]"""));

		if (!String.IsNullOrEmpty(settings.Domain))
		{
			AnsiConsole.Write(new Markup(@$" --domain ""[green]{settings.Domain}[/]"""));
		}

		if (!String.IsNullOrEmpty(settings.Status))
		{
			AnsiConsole.Write(new Markup(@$" --status ""[green]{settings.Status}[/]"""));
		}

		// since priority is always given
		AnsiConsole.Write(new Markup($@" --priority [green]{settings.Priority}[/]"));

		if (!String.IsNullOrEmpty(settings.DueDate))
		{
			AnsiConsole.Write(new Markup(@$" --due-date ""[green]{settings.DueDate}[/]"""));
		}

		if (!String.IsNullOrEmpty(settings.Description))
		{
			AnsiConsole.Write(new Markup(@$" --description ""[green]{settings.Description}[/]"""));
		}

		AnsiConsole.Write("\n");
		
		AnsiConsole.WriteLine();
	}

	private string ValidateDomain(string domain)
	{
		string result = ProjectData.GetProjectName(domain);
		if (String.IsNullOrEmpty(result))
		{
			Exception e = new("Domain name does not exist in the database.");
			throw e;
		}

		return result;
	}

	private string ValidateStatus(string status)
	{
		switch (status.ToLower())
		{
			case "todo":        return "todo";
			case "doing":       return "doing";
			case "in-progress": return "in-progress";
			case "on-hold":     return "on-hold";
			case "later":       return "later";
			default:
				Exception e =
					new("The given status is not found." + "\n" +
					    "Consider creating a new label, or maybe there's a typo?");
				throw e;
		}
	}
}