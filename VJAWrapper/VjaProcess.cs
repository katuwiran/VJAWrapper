using System.Diagnostics;
using System.Text;

namespace VjaWrapper;

public class VjaProcess
{
	/// <summary>
	/// This constructor uses the domain syntax.
	/// </summary>
	private VjaProcess(string arguments)
	{
		Process process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName               = "vja.exe",
				Arguments              = arguments,
				RedirectStandardOutput = true,
				RedirectStandardError  = true,
			}
		};

		process.OutputDataReceived += (sender, args) => Console.WriteLine(args.Data);
		process.ErrorDataReceived  += (sender, args) => Console.WriteLine(args.Data);

		process.Start();
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		process.WaitForExit();
	}

	/// <summary>
	/// This is to process arguments using the domain syntax
	/// </summary>
	/// <param name="ProcessArguments"></param>
	/// <returns>string</returns>
	public static void Start(Arguments arguments)
	{
		StringBuilder result = new StringBuilder();

		// Title
		result.Append(@$"add ""{arguments.Title}""");

		// Domain
		if (!String.IsNullOrEmpty(arguments.DomainName))
		{
			result.Append(@$" -o ""{arguments.DomainName}""");
			result.Append(@$" -l ""{arguments.DomainLabel}""");
		}

		// Special Case
		if (!String.IsNullOrEmpty(arguments.SpecialCaseName))
		{
			result.Append(@$" -l ""{arguments.SpecialCaseName}""");
			result.Append(@$" -l ""{arguments.SpecialCaseLabel}""");
			result.Append(@$" -o ""{arguments.Subject}""");
		}

		// Status
		if (!String.IsNullOrEmpty(arguments.Status))
		{
			result.Append(@$" -l ""{arguments.Status}""");
		}

		// Priority
		result.Append($@" -p ""{arguments.Priority}""");

		// Due Date
		if (!String.IsNullOrEmpty(arguments.DueDate))
		{
			result.Append(@$" -d ""{arguments.DueDate}""");
		}

		// Start Date
		if (!String.IsNullOrEmpty(arguments.StartDate))
		{
			result.Append(@$" --start ""{arguments.StartDate}""");
		}

		// End Date
		if (!String.IsNullOrEmpty(arguments.EndDate))
		{
			result.Append(@$" --end ""{arguments.EndDate}""");
		}

		// Description
		if (!String.IsNullOrEmpty(arguments.Description))
		{
			result.Append(@$" -n ""{arguments.Description}""");
		}

		// forced flag
		if (arguments.IsForced)
		{
			result.Append(" --force");
		}
		
		// Miscellaneous
		if (!String.IsNullOrEmpty(arguments.Miscellaneous))
		{
			result.Append(@$" ""{arguments.Miscellaneous}""".Replace("\\", "").Replace("/", "").Replace("!", ""));
		}
		
#if DEBUG
		Console.WriteLine("Current arguments to VJA: " + result.ToString());
#endif

		VjaProcess process = new VjaProcess(result.ToString());
	}

	public class Arguments
	{
		public string Title            { get; set; } = "";
		public string DomainName       { get; set; } = "";
		public string DomainLabel      { get; set; } = "";
		public string SpecialCaseName  { get; set; } = "";
		public string SpecialCaseLabel { get; set; } = "";
		public string Subject          { get; set; } = "";
		public string Status           { get; set; } = "";
		public int    Priority         { get; set; }
		public string DueDate          { get; set; } = "";
		public string StartDate        { get; set; } = "";
		public string EndDate          { get; set; } = "";
		public string Description      { get; set; } = "";
		public string Miscellaneous    { get; set; } = "";
		public bool   IsForced         { get; set; }
	}
}