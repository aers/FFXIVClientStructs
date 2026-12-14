using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YamlDotNet.Serialization;

namespace CExporter;

public class Program {
    private const string DataFileName = "data.yml";

    public static int Main(string[] args) {
        var quiet = args.Contains("--quiet");
        var noWrite = args.Contains("--no-write");
        var log = new Log(quiet);
        var stopwatch = Stopwatch.StartNew();

        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        while (dir.FullName.Contains("scripts") && !dir.FullName.EndsWith("scripts")) {
            dir = dir.Parent!;
        }
        while (!dir.FullName.Contains("scripts") && !dir.FullName.EndsWith("scripts")) {
            dir = dir.GetDirectories("scripts", SearchOption.AllDirectories).FirstOrDefault() ?? dir.Parent!;
        }

        var dataTask = Task.Run(() => new DeserializerBuilder()
            .IgnoreUnmatchedProperties()
            .Build()
            .Deserialize<DataDefinition>(File.ReadAllText(Path.Combine(dir.FullName, DataFileName))));

        var exporter = new Exporter(log);
        exporter.ProcessTypes();
        exporter.ProcessStaticFunctions();
        exporter.VerifyNoOverlap();
        // GetResult gives the original exception and not an AggregateException.
        var data = dataTask.GetAwaiter().GetResult();
        exporter.VerifyNoNameOverlap(data);
        exporter.ProcessDefinedVTables(data);
        exporter.VerifyDependencies();

        log.Info($"Processed all types in: {stopwatch.Elapsed}");
        stopwatch.Restart();

        foreach (var warning in exporter.Warnings) {
            Console.WriteLine(warning);
        }

        foreach (var error in exporter.Errors) {
            Console.Error.WriteLine(error);
        }

        var exitCode = 0;
        if (!noWrite) {
            WriteErrors(dir, exporter.Errors);
            Exporter.Write(dir, exporter.Serialize());
            log.Info($"Files written in: {stopwatch.Elapsed}");
        }

#if DEBUG
        // CI examines errors.txt and not the exit code.
        if (exporter.Errors.Count > 0)
            exitCode = 1;
#endif
        return exitCode;
    }

    private static void WriteErrors(DirectoryInfo dir, IReadOnlyList<string> errors) {
        var errorFile = new FileInfo(Path.Combine(dir.FullName, "errors.txt"));
        if (errors.Count <= 20) {
            errorFile.WriteFile(string.Join("\n", errors));
            return;
        }
        var sb = new StringBuilder();
        sb.AppendLine("<details>");
        sb.AppendLine();
        foreach (var error in errors) {
            sb.AppendLine(error);
        }
        sb.Append("</details>");
        errorFile.WriteFile(sb.ToString());
    }
}
