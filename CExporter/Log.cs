using System;

namespace CExporter;

public sealed class Log(bool quiet) {
    public void Info(string message = "") {
        if (!quiet) Console.WriteLine(message);
    }

    public void BeginGroup(string title) => Info($"::group::{title}");

    public void EndGroup() => Info("::endgroup::");
}
