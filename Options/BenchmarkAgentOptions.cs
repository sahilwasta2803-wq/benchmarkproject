namespace BenchmarkComparison.Options
{
    /// <summary>
    /// Options that control how the benchmark agent is installed and configured for a project.
    /// </summary>
    public enum BenchmarkAgentPackageSource
    {
        NuGet,
        PrivateFeed,
        AzureArtifacts,
        GitHubPackages
    }

    /// <summary>
    /// Configuration settings for the reusable BenchmarkAgent package.
    /// </summary>
    public sealed class BenchmarkAgentOptions
    {
        public const string SectionName = "BenchmarkAgent";

        /// <summary>
        /// Enables or disables the benchmark agent registration.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// The package identifier used when installing BenchmarkAgent.
        /// </summary>
        public string PackageId { get; set; } = "BenchmarkAgent";

        /// <summary>
        /// The package version to resolve.
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// The feed type to use when resolving the package.
        /// </summary>
        public BenchmarkAgentPackageSource PackageSource { get; set; } = BenchmarkAgentPackageSource.NuGet;

        /// <summary>
        /// Optional feed URL for private feeds, Azure Artifacts, or GitHub Packages.
        /// </summary>
        public string? FeedUrl { get; set; }

        /// <summary>
        /// Optional username for authenticated feeds.
        /// </summary>
        public string? Username { get; set; }

        /// <summary>
        /// Optional token or PAT for authenticated feeds.
        /// </summary>
        public string? Token { get; set; }

        /// <summary>
        /// Allows prerelease package versions when resolving the package.
        /// </summary>
        public bool AllowPrerelease { get; set; }

        /// <summary>
        /// Additional package sources to try when resolving the package.
        /// </summary>
        public List<string> AdditionalSources { get; set; } = new();
    }
}
