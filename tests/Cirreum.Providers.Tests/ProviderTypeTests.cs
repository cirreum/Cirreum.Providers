namespace Cirreum.Providers.Tests;

using Cirreum.Providers;

public sealed class ProviderTypeTests {

	// The names are the section names in appsettings.json, so a rename breaks configuration.
	[Fact]
	public void Members_KeepTheirNamesAndValues() {
		Enum.GetValues<ProviderType>().ToDictionary(type => type.ToString(), type => (int)type)
			.Should().BeEquivalentTo(new Dictionary<string, int> {
				["None"] = 0,
				["Secrets"] = 2,
				["Messaging"] = 3,
				["Storage"] = 4,
				["Persistence"] = 5,
				["Communications"] = 6,
				["Identity"] = 7,
				["Invocation"] = 8,
				["Authentication"] = 9
			});
	}

}
