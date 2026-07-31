namespace Elita.Knowledge.Loader.Models;
public sealed record KnowledgeFile(string Path, string FileName, string Checksum, DateTime LastWriteTimeUtc);
