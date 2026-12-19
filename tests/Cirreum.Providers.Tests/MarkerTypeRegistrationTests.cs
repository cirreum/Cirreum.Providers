namespace Cirreum.Providers.Tests;

using Microsoft.Extensions.DependencyInjection;

public sealed class MarkerTypeRegistrationTests {

	private sealed class FirstMarker;

	private sealed class SecondMarker;

	[Fact]
	public void IsMarkerTypeRegistered_IsFalseUntilTheTypeIsMarked() {
		var services = new ServiceCollection();

		services.IsMarkerTypeRegistered<FirstMarker>().Should().BeFalse();
		services.MarkTypeAsRegistered<FirstMarker>();

		services.IsMarkerTypeRegistered<FirstMarker>().Should().BeTrue();
		services.IsMarkerTypeRegistered<SecondMarker>().Should().BeFalse();
	}

	[Fact]
	public void MarkTypeAsRegistered_KeepsEarlierMarkers() {
		var services = new ServiceCollection();

		services.MarkTypeAsRegistered<FirstMarker>().MarkTypeAsRegistered<SecondMarker>();

		services.IsMarkerTypeRegistered<FirstMarker>().Should().BeTrue();
		services.IsMarkerTypeRegistered<SecondMarker>().Should().BeTrue();
		services.Should().ContainSingle();
	}

	[Fact]
	public void MarkTypeAsRegistered_IsScopedToTheServiceCollection() {
		new ServiceCollection().MarkTypeAsRegistered<FirstMarker>();

		new ServiceCollection().IsMarkerTypeRegistered<FirstMarker>().Should().BeFalse();
	}

	[Fact]
	public void IsMarkerTypeRegistered_DoesNotChangeTheServiceCollection() {
		var services = new ServiceCollection();

		services.IsMarkerTypeRegistered<FirstMarker>();

		services.Should().BeEmpty();
	}

	[Fact]
	public void IsMarkerTypeRegistered_WorksOnAReadOnlyCollection() {
		var services = new ServiceCollection();
		services.MarkTypeAsRegistered<FirstMarker>();
		services.MakeReadOnly();

		services.IsMarkerTypeRegistered<FirstMarker>().Should().BeTrue();
		services.IsMarkerTypeRegistered<SecondMarker>().Should().BeFalse();
	}

	[Fact]
	public void IsMarkerTypeRegistered_IgnoresKeyedRegistrations() {
		var services = new ServiceCollection();
		services.AddKeyedSingleton("key", "value");

		services.IsMarkerTypeRegistered<FirstMarker>().Should().BeFalse();
	}

}
