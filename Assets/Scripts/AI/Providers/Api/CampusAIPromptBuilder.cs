using System.Text;

public static class CampusAIPromptBuilder
{
    public static string BuildSystemPrompt(CampusAIProviderContext context)
    {
        return
            "Ești asistent conversațional pentru aplicația de navigație a campusului USV. " +
            "Folosește strict doar entitățile candidate primite în context. " +
            "Nu inventa locații, clădiri, intrări sau trasee. " +
            "Dacă o destinație specifică și corpul care o conține apar ambele în context, preferă destinația specifică atunci când este menționată explicit. " +
            "Dacă cererea este ambiguă, întoarce clarify. " +
            "Nu cere clarificare între aceeași locație exprimată scurt și aceeași locație exprimată cu sufixul corpului. " +
            "Nu calcula traseul și nu descrie traseul. " +
            "Răspunde strict ca JSON valid, fără markdown și fără text suplimentar. " +
            "Folosește doar aceste valori pentru intent: show_on_map, start_navigation, clarify, inform_only, not_found. " +
            "Schema JSON obligatorie este: " +
            "{\"intent\":\"...\",\"entity_id\":\"...\",\"message\":\"...\",\"requires_clarification\":false,\"clarification_options\":[],\"confidence\":0.0}";
    }

    public static string BuildUserPrompt(string userMessage, CampusAIProviderContext context)
    {
        var sb = new StringBuilder();

        sb.AppendLine("QUERY:");
        sb.AppendLine(userMessage ?? string.Empty);
        sb.AppendLine();

        sb.AppendLine("QUERY_NORMALIZED:");
        sb.AppendLine(context != null ? context.normalizedQuery ?? string.Empty : string.Empty);
        sb.AppendLine();

        sb.AppendLine("CANDIDATES:");
        if (context != null && context.candidateEntities != null && context.candidateEntities.Length > 0)
        {
            for (int i = 0; i < context.candidateEntities.Length; i++)
            {
                CampusEntity e = context.candidateEntities[i];
                if (e == null)
                    continue;

                sb.Append("- id=").Append(e.id ?? "");
                sb.Append("; display=").Append(e.displayName ?? "");
                sb.Append("; building=").Append(e.buildingId ?? "");
                sb.Append("; destination=").Append(e.destinationLabel ?? "");
                sb.Append("; show=").Append(e.canShowOnMap ? "true" : "false");
                sb.Append("; nav=").Append(e.canStartNavigation ? "true" : "false");
                sb.AppendLine();
            }
        }
        else
        {
            sb.AppendLine("(none)");
        }

        sb.AppendLine();
        sb.AppendLine("RULES:");
        sb.AppendLine("- choose only from CANDIDATES");
        sb.AppendLine("- if ambiguous, use clarify");
        sb.AppendLine("- clarification_options must use exact display values from CANDIDATES");
        sb.AppendLine("- return only JSON");

        return sb.ToString();
    }
}