using Google.Ads.GoogleAds.V21.Services;

namespace SearchSettingsMRE;

internal class Program
{
	static void Main(string[] args)
	{
		SearchSettings settings = new SearchSettings() { OmitResults = true, ReturnTotalResultsCount = true };

		if (settings.ReturnTotalResultsCount) Console.WriteLine(settings);
	}
}
