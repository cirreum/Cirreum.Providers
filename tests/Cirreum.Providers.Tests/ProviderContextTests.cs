namespace Cirreum.Providers.Tests;

using Cirreum.Providers;

public sealed class ProviderContextTests {

	// One test covers the whole life of the value: it is set once per process.
	[Fact]
	public void RuntimeType_IsSetOnce() {
		var get = () => ProviderContext.GetRuntimeType();
		var set = () => ProviderContext.SetRuntimeType(ProviderRuntimeType.WebApp);

		get.Should().Throw<InvalidOperationException>();
		set();

		get().Should().Be(ProviderRuntimeType.WebApp);
		set.Should().Throw<InvalidOperationException>();
	}

}
