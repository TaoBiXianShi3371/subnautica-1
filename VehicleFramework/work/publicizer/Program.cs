using System;
using System.Collections.Generic;
using System.IO;
using Mono.Cecil;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length < 2 || args.Length % 2 != 0)
        {
            Console.Error.WriteLine("usage: Publicizer <input.dll> <output.dll> [<input> <output> ...]");
            return 2;
        }

        for (int i = 0; i < args.Length; i += 2)
        {
            Publicize(args[i], args[i + 1]);
        }

        return 0;
    }

    private static void Publicize(string inputPath, string outputPath)
    {
        string input = Path.GetFullPath(inputPath);
        string output = Path.GetFullPath(outputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(output));

        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(input));

        using var assembly = AssemblyDefinition.ReadAssembly(input, new ReaderParameters { AssemblyResolver = resolver });
        int types = 0, members = 0, skipped = 0;

        foreach (var type in assembly.MainModule.Types)
        {
            types += Visit(type, ref members, ref skipped);
        }

        assembly.Write(output);
        Console.WriteLine($"{Path.GetFileName(input)}: {types} types, {members} members publicized, {skipped} fields left private");
    }

    private static int Visit(TypeDefinition type, ref int members, ref int skipped)
    {
        int count = 1;
        if (type.IsNested)
        {
            type.IsNestedPublic = true;
        }
        else
        {
            type.IsPublic = true;
        }

        foreach (var nested in type.NestedTypes)
        {
            count += Visit(nested, ref members, ref skipped);
        }

        // A field with the same name as an event or property becomes ambiguous once it is made public, so
        // those backing fields stay private.
        var reserved = new HashSet<string>(StringComparer.Ordinal);
        foreach (var evt in type.Events)
        {
            reserved.Add(evt.Name);
        }

        foreach (var property in type.Properties)
        {
            reserved.Add(property.Name);
        }

        foreach (var field in type.Fields)
        {
            if (field.IsPublic)
            {
                continue;
            }

            if (reserved.Contains(field.Name))
            {
                skipped++;
                continue;
            }

            field.IsPublic = true;
            members++;
        }

        foreach (var method in type.Methods)
        {
            if (!method.IsPublic)
            {
                method.IsPublic = true;
                members++;
            }
        }

        foreach (var property in type.Properties)
        {
            if (property.GetMethod != null && !property.GetMethod.IsPublic) { property.GetMethod.IsPublic = true; members++; }
            if (property.SetMethod != null && !property.SetMethod.IsPublic) { property.SetMethod.IsPublic = true; members++; }
        }

        foreach (var evt in type.Events)
        {
            if (evt.AddMethod != null && !evt.AddMethod.IsPublic) { evt.AddMethod.IsPublic = true; members++; }
            if (evt.RemoveMethod != null && !evt.RemoveMethod.IsPublic) { evt.RemoveMethod.IsPublic = true; members++; }
            if (evt.InvokeMethod != null && !evt.InvokeMethod.IsPublic) { evt.InvokeMethod.IsPublic = true; members++; }
        }

        return count;
    }
}
