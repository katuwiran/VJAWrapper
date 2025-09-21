using System.Diagnostics;
using System.Text;

namespace VjaWrapper;

public class VjaProcess
{
	public VjaProcess(string title, string domain, string domainLabel, string status, int priority, string dueDate,
	                  string startDate, string endDate,
	                  string description, string miscellaneous)
	{
		string arguments = ProcessArguments(title, domain, domainLabel, status, priority, dueDate, startDate, endDate,
		                                    description,
		                                    miscellaneous);
		Console.WriteLine(arguments);
		Process.Start(new ProcessStartInfo()
		{
			FileName = "vja.exe",
			// CreateNoWindow = true,
			// WindowStyle = ProcessWindowStyle.Hidden,
			// UseShellExecute = false,
			Arguments = arguments,
		});
		// Console.WriteLine("UwU?");
	}

	public static string ProcessArguments(string title, string domain, string domainLabel, string status, int priority,
	                                      string dueDate, string startDate, string endDate, string description,
	                                      string miscellaneous)
	{
		StringBuilder result = new StringBuilder();

		result.Append(@$"add ""{title}""");

		if (!String.IsNullOrEmpty(domain))
		{
			result.Append(@$" -o ""{domain}""");
			result.Append(@$" -l ""{domainLabel}""");
		}

		if (!String.IsNullOrEmpty(status))
		{
			result.Append(@$" -l ""{status}""");
		}

		result.Append($@" -p ""{priority}""");

		if (!String.IsNullOrEmpty(dueDate))
		{
			result.Append(@$" -d ""{dueDate}""");
		}

		if (!String.IsNullOrEmpty(startDate))
		{
			result.Append(@$" --start ""{startDate}""");
		}

		if (!String.IsNullOrEmpty(endDate))
		{
			result.Append(@$" --end ""{endDate}""");
		}

		if (!String.IsNullOrEmpty(description))
		{
			result.Append(@$" -n ""{description}""");
		}

		if (!String.IsNullOrEmpty(miscellaneous))
		{
			result.Append(@$" ""{miscellaneous}""".Replace("\\", "").Replace("/",""));
		}

		return result.ToString();
	}
}