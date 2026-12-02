using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Common.ConfigurationParser;

public class SectionParser
{
	private FileReader _reader;

	private static readonly Regex SectionPattern = new Regex("^\\[(.*)\\]$");

	private static readonly Regex PairPattern = new Regex("^([\\S][^:]+)[\\s]*:[\\s]*(.*)$");

	private static readonly Regex ContinuationPattern = new Regex("^[\\s]+[\\S]+");

	public Dictionary<string, Section> Sections { get; private set; }

	public SectionParser(FileReader reader)
	{
		_reader = reader;
		EnsureFileBeginsWithSection();
		InitSections();
	}

	private void InitSections()
	{
		Sections = new Dictionary<string, Section>();
		_reader.Lines.All(delegate(string line)
		{
			ParseLine(line);
			return true;
		});
	}

	private void ParseLine(string line)
	{
		if (SectionPattern.IsMatch(line))
		{
			InitNewSectionFromLine(line);
		}
		if (PairPattern.IsMatch(line))
		{
			AddKeyValuePairToLastSectionFromLine(line);
		}
		if (ContinuationPattern.IsMatch(line))
		{
			AppendToLastSectionValueFromLine(line);
		}
	}

	private void InitNewSectionFromLine(string line)
	{
		string text = SectionPattern.Match(line).Groups[1].Value.Trim();
		Sections.Add(text, new Section(text));
	}

	private void AddKeyValuePairToLastSectionFromLine(string line)
	{
		Match match = PairPattern.Match(line);
		string key = match.Groups[1].Value.Trim();
		string value = match.Groups[2].Value;
		Sections[Sections.Last().Key].Add(key, value);
	}

	private void AppendToLastSectionValueFromLine(string line)
	{
		string key = Sections.Last().Key;
		KeyValuePair<string, string> keyValuePair = Sections[key].LastOrDefault();
		if (keyValuePair.Equals(default(KeyValuePair<string, string>)))
		{
			throw new ArgumentException("Section contains invalid key format");
		}
		Sections[key][keyValuePair.Key] += line;
	}

	private void EnsureFileBeginsWithSection()
	{
		if (!SectionPattern.IsMatch(_reader.Lines[0]))
		{
			throw new ArgumentException($"{_reader.Lines[0]} - Beginning line is not a valid section heading");
		}
	}
}
