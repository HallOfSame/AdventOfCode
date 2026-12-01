using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Helpers.Maps;

namespace Helpers.FileReaders;

public class GridFileReader
{
    public static async Task<List<CoordinateWithCharacter>> ReadInputFromFile()
    {
        await using var file = File.OpenRead("PuzzleInput.txt");
        using var reader = new StreamReader(file);

        var strings = new List<string>();

        string? nextLine;
        while ((nextLine = await reader.ReadLineAsync()) is not null)
        {
            strings.Add(nextLine);
        }

        // Reverse to make the origin the bottom left
        strings.Reverse();

        var strLength = strings[0]
            .Length;

        var outputs = new List<CoordinateWithCharacter>();

        for (var y = 0; y < strings.Count; y++)
        for (var x = 0; x < strLength; x++)
            outputs.Add(new CoordinateWithCharacter(new Coordinate(x, y))
            {
                Value = strings[y][x]
            });

        return outputs;
    }

    public static async Task<List<CoordinateWithCharacter>> ReadFromString(string input)
    {
        // TODO database only gives \n I guess?
        var strings = input.Split('\n').ToList();

        // Reverse to make the origin the bottom left
        strings.Reverse();

        // Remove a trailing empty line if it exists
        if (strings[0] == string.Empty)
        {
            strings.RemoveAt(0);
        }

        var strLength = strings[0]
            .Length;

        var outputs = new List<CoordinateWithCharacter>();

        for (var y = 0; y < strings.Count; y++)
        for (var x = 0; x < strLength; x++)
            outputs.Add(new CoordinateWithCharacter(new Coordinate(x, y))
            {
                Value = strings[y][x]
            });

        return outputs;
    }
}

public class CoordinateWithCharacter(Coordinate coordinate) : ObjectWithCoordinateEquality(coordinate)
{
    public char Value { get; set; }
}

public class CoordinateWithValue<T>(Coordinate coordinate) : ObjectWithCoordinateEquality(coordinate)
{
    public required T Value { get; set; }
}