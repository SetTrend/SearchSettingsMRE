# Google Ads .NET Client API SearchSettings Issue

This repository is a minimum reproducible example, depicting a bug in the Google Ads .NET client API NuGet package's [`SearchSettings`](https://github.com/googleads/google-ads-dotnet/blob/ada966e1983b655e82172b6c3e7d9b091b522377/Google.Ads.GoogleAds/src/V21/GoogleAdsServiceClient.g.cs#L75) object.

While debugging, the debugger crashes when evaluating a `SearchSettings` object:

![Screenshot](./screenshot.png)

See [this issue](https://github.com/googleads/google-ads-dotnet/issues/616) for details.