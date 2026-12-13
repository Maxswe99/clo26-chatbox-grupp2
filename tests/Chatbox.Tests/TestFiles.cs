namespace Chatbox.Tests;

/// <summary>Läser en sparad JSON-fil ur TestData. Samma svar varje gång, utan nätverk och utan nyckel.</summary>
internal static class TestFiles
{
    public static string Read(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", name));
}
