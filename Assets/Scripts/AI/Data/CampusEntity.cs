using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class CampusEntity
{
    [Header("Identity")]
    public string id;
    public string displayName;

    [Header("Mapping către sistemul existent")]
    public string buildingId;
    public string destinationLabel;
    public string preferredEntranceId;

    [Header("Tip și descriere")]
    public CampusEntityType entityType = CampusEntityType.Unknown;

    [TextArea(2, 4)]
    public string shortDescription;

    [Header("Search / semantic")]
    public string[] aliases = Array.Empty<string>();
    public string[] keywords = Array.Empty<string>();
    public string[] specialRules = Array.Empty<string>();

    [Header("Capabilities")]
    public bool canShowOnMap = true;
    public bool canStartNavigation = true;

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(id)
            && !string.IsNullOrWhiteSpace(displayName);
    }

    public IEnumerable<string> GetAllSearchTerms()
    {
        var terms = new List<string>();

        if (!string.IsNullOrWhiteSpace(displayName))
            terms.Add(displayName);

        if (!string.IsNullOrWhiteSpace(buildingId))
            terms.Add(buildingId);

        if (aliases != null)
            terms.AddRange(aliases.Where(x => !string.IsNullOrWhiteSpace(x)));

        if (keywords != null)
            terms.AddRange(keywords.Where(x => !string.IsNullOrWhiteSpace(x)));

        return terms
            .Select(Normalize)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct();
    }

    public bool MatchesRawText(string rawText)
    {
        string query = Normalize(rawText);
        if (string.IsNullOrWhiteSpace(query))
            return false;

        foreach (var term in GetAllSearchTerms())
        {
            if (term == query || term.StartsWith(query) || term.Contains(query))
                return true;
        }

        return false;
    }

    public bool HasSpecialRule(string rule)
    {
        if (string.IsNullOrWhiteSpace(rule) || specialRules == null)
            return false;

        string normalizedRule = Normalize(rule);
        return specialRules.Any(x => Normalize(x) == normalizedRule);
    }

    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        value = value.ToLowerInvariant().Trim();

        return value
            .Replace("ă", "a")
            .Replace("â", "a")
            .Replace("î", "i")
            .Replace("ș", "s")
            .Replace("ş", "s")
            .Replace("ț", "t")
            .Replace("ţ", "t");
    }

    public override string ToString()
    {
        return $"CampusEntity(id='{id}', displayName='{displayName}', buildingId='{buildingId}', destinationLabel='{destinationLabel}', type={entityType})";
    }
}