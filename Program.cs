using System;
using System.CommandLine;
using System.IO;
using System.Collections.Generic;

// =============================
// Create "bundle" command
// =============================
var bundleCommand = new Command("bundle", "Bundle code files into a single file.");

// =============================
// Create "rsp" command
// =============================
var rspCommand = new Command("rsp", "A helper command that creates a response file (.rsp).");

// Command handler for "rsp"
rspCommand.SetHandler(() =>
{
    Console.WriteLine("1Hi! Please enter your name:");
    var name = Console.ReadLine();

    Console.WriteLine("Enter the name of the file you want to create:");
    var output = Console.ReadLine();
    var newOutput = new FileInfo(output);

    Console.WriteLine("Enter the desired programming languages (comma-separated, e.g. cs,js):");
    var languages = Console.ReadLine();

    Console.WriteLine("Would you like to display the file path? (y/n)");
    var n = Console.ReadLine();
    var note = n == "y";

    Console.WriteLine("How would you like to sort the files? (type/ab)");
    var s = Console.ReadLine();
    var sort = s == "type" ? "type" : "ab";

    Console.WriteLine("Would you like to remove empty lines from the files? (y/n)");
    var e = Console.ReadLine();
    var removeEmptyLines = e == "y";

    Console.WriteLine("Would you like to add your name as the author? (y/n)");
    var au = Console.ReadLine();
    var author = au == "y" ? name : "";

    Console.WriteLine("Now run: fib bundle @\"rsp.rsp\"");

    // Create rsp file
    using (var writerRsp = File.CreateText("rsp.rsp"))
    {
        writerRsp.WriteLine($"--o {newOutput}");
        writerRsp.WriteLine($"--language {languages}");
        writerRsp.WriteLine($"--note {note}");
        writerRsp.WriteLine($"--sort {sort}");
        writerRsp.WriteLine($"--empty {removeEmptyLines}");
        writerRsp.WriteLine($"--author {author}");
    }
});

// =============================
// Define command options
// =============================
var bundleOption = new Option<FileInfo>(new[] { "--output", "--o" }, "The output file path and name.");
var language = new Option<string>(new[] { "--language", "--l" }, "A comma-separated list of file types.") { IsRequired = true };
var note = new Option<bool>(new[] { "--note", "--n" }, "Include the file path as a comment above each file.");
var sort = new Option<string>(new[] { "--sort", "--s" }, "Sorting method: by 'type' or alphabetically ('ab').");
var empty = new Option<bool>(new[] { "--empty", "--e" }, "Remove empty lines from each file.");
var author = new Option<string>(new[] { "--author", "--a" }, "Add an author name at the top of the file.");

bundleCommand.AddOption(bundleOption);
bundleCommand.AddOption(language);
bundleCommand.AddOption(note);
bundleCommand.AddOption(sort);
bundleCommand.AddOption(empty);
bundleCommand.AddOption(author);

// =============================
// Handler for "bundle" command
// =============================
bundleCommand.SetHandler((output, language, note, sort, empty, author) =>
{
    try
    {
        Console.WriteLine("Bundling files...");

        // Get all files in the current directory
        string[] files = Directory.GetFiles(Directory.GetCurrentDirectory());

        // Remove unwanted file types
        string l = language.Replace("bin", string.Empty)
                           .Replace("db", string.Empty)
                           .Replace("debug", string.Empty)
                           .Replace("rsp", string.Empty);

        string[] arrLanguage = l.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var realFiles = new List<string>();

        // Filter files by selected languages
        if (!language.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            for (int i = 0; i < arrLanguage.Length; i++)
                arrLanguage[i] = "." + arrLanguage[i].Trim();

            foreach (var file in files)
            {
                foreach (var ext in arrLanguage)
                {
                    if (Path.GetExtension(file).Equals(ext, StringComparison.OrdinalIgnoreCase))
                        realFiles.Add(file);
                }
            }
        }
        else
        {
            // Include all files except unwanted extensions
            foreach (var file in files)
            {
                var ext = Path.GetExtension(file);
                if (ext != ".rsp" && ext != ".bin" && ext != ".debug" && ext != ".db")
                    realFiles.Add(file);
            }
        }

        // Sort files
        if (sort.Equals("ab", StringComparison.OrdinalIgnoreCase))
            realFiles.Sort();
        else
            realFiles.Sort((x, y) => Path.GetExtension(x).CompareTo(Path.GetExtension(y)));

        // Write bundled content to output file
        using (StreamWriter writer = new StreamWriter(output.FullName, append: true))
        {
            if (!string.IsNullOrWhiteSpace(author))
                writer.WriteLine($"\n// Author: {author}\n");

            foreach (var file in realFiles)
            {
                if (note)
                    writer.WriteLine($"// Source: {file}\n");

                var allText = File.ReadAllLines(file);

                foreach (var line in allText)
                {
                    if (empty)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            writer.WriteLine(line);
                    }
                    else
                    {
                        writer.WriteLine(line);
                    }
                }

                writer.WriteLine(); // Blank line between files
            }
        }

        Console.WriteLine("✅ Bundling complete!");
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Error: The specified file path is invalid.");
    }
    catch (Exception e)
    {
        Console.WriteLine("Error: " + e.Message);
    }
}, bundleOption, language, note, sort, empty, author);

// =============================
// Root command setup
// =============================
var rootCommand = new RootCommand("Root command for the File Bundler CLI tool.");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(rspCommand);

// Run the CLI
await rootCommand.InvokeAsync(args);
