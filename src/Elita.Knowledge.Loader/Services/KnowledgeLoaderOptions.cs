namespace Elita.Knowledge.Loader.Services;
public sealed class KnowledgeLoaderOptions { public string FolderPath { get; set; } = null!; public int ScanIntervalSeconds { get; set; } = 30; public int MaxRetryAttempts { get; set; } = 3; }
