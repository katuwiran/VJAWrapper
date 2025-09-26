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

		[Description("Special cases for specialized logic. Caveat emptor.")]
		[CommandArgument(1, "[SPECIAL CASES]")]
		[DefaultValue("")]
		public string SpecialCase { get; set; }

		[Description("Domain of the task to be added.")]
		[CommandOption("-o|--domain")]
		public string Domain { get; set; }

		[Description("Status of the task to be added. Possible values: todo/doing/in-progress/on-hold/later")]
		[CommandOption("-s|--status")]
		public string? Status { get; set; }

		[Description("Priority of the task to be added. Ranges 0-5.")]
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

		[Description("Description of the task to be added.")]
		[CommandOption("--subject")]
		public string? Subject { get; set; }

		[Description("Force creation of task (--force)")]
		[CommandOption("-f|--force")]
		[DefaultValue(false)]
		public bool IsForced { get; set; }

		[Description("Miscellaneous VJA commands I'm too lazy to care about.")]
		[CommandOption("-m|--misc")]
		public string? Miscellaneous { get; set; }
	}

	public override int Execute(CommandContext context, Settings settings)
	{
#if DEBUG
		ShowInput(settings);
#endif
		string title            = "";
		string domainName       = "";
		string domainLabel      = "";
		string status           = "";
		string description      = "";
		string dueDate          = settings.DueDate;
		string startDate        = settings.StartDate;
		string endDate          = settings.EndDate;
		int    priority         = settings.Priority;
		string miscellaneous    = settings.Miscellaneous;
		string specialCaseName  = settings.SpecialCase;
		string specialCaseLabel = "";
		string subject          = settings.Subject;
		bool   isForced         = settings.IsForced;

		if (!String.IsNullOrEmpty(settings.Title))
		{
			title = settings.Title;
		}

		// Domain and Special Case are mutually exclusive 
		if (!String.IsNullOrEmpty(settings.Domain) && !String.IsNullOrWhiteSpace(settings.SpecialCase))
		{
			Exception e = new Exception("You can't have a domain and a special case at the same time!!!");
			throw e;
		}

		// Special Cases need an output Subject
		if (!String.IsNullOrEmpty(settings.SpecialCase) && String.IsNullOrWhiteSpace(settings.Subject))
		{
			Exception e = new Exception("Special cases need an output project! Use --subject [subject]");
			throw e;
		}

		if (!String.IsNullOrEmpty(settings.Domain))
		{
			domainName  = ValidateDomain(settings.Domain);
			domainLabel = ProjectData.GetProjectLabel(settings.Domain);
		}

		if (!String.IsNullOrEmpty(settings.SpecialCase))
		{
			specialCaseName  = settings.SpecialCase;
			specialCaseLabel = ProjectData.GetSpecialCaseLabel(specialCaseName);
			subject          = settings.Subject;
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

		VjaProcess.Arguments arguments = new()
		{
			Title            = title,
			DomainName       = domainName,
			DomainLabel      = domainLabel,
			SpecialCaseName  = specialCaseName,
			SpecialCaseLabel = specialCaseLabel,
			Subject          = subject,
			Status           = status,
			Priority         = priority,
			DueDate          = dueDate,
			StartDate        = startDate,
			EndDate          = endDate,
			Description      = description,
			Miscellaneous    = miscellaneous,
			IsForced         = isForced,
		};
		VjaProcess.Start(arguments);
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
		if (!String.IsNullOrEmpty(settings.SpecialCase))
		{
			AnsiConsole.Write(new Markup(@$" ""[green]{settings.SpecialCase}[/]"""));
		}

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

	private string ValidateSpecialCase(AddCommand.Settings settings)
	{
		if (!String.IsNullOrEmpty(settings.Domain.ToLower()))
		{
			Exception e = new("You can't use special cases if you've specified a domain!!!!");
			throw e;
		}

		switch (settings.SpecialCase.ToLower())
		{
			case "assignment":  return "assignment";
			case "exam":        return "exam";
			case "requirement": return "requirement";
			default:
				Exception e = new("The given special case is not found.");
				throw e;
		}
	}

	public void SpecialCaseConstructor(string specialCase)
	{
	}

	public void CreateAssignment()
	{
	}
}