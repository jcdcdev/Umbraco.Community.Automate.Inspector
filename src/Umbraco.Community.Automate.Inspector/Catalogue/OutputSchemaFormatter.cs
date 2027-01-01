using System.Text.Json;

namespace Umbraco.Community.Automate.Inspector.Catalogue;

public sealed record OutputSchemaProperty(string Name, string Type, string? Description, bool IsRequired);

public static class OutputSchemaFormatter
{
    public static IReadOnlyList<OutputSchemaProperty> GetProperties(Dictionary<string, object?>? schema)
    {
        if (schema is null)
        {
            return [];
        }

        JsonElement element;
        try
        {
            element = JsonSerializer.SerializeToElement(schema);
        }
        catch (Exception)
        {
            return [];
        }

        if (element.ValueKind != JsonValueKind.Object ||
            !element.TryGetProperty("properties", out var properties) ||
            properties.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        var required = new HashSet<string>(StringComparer.Ordinal);
        if (element.TryGetProperty("required", out var requiredElement) &&
            requiredElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in requiredElement.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    required.Add(item.GetString() ?? string.Empty);
                }
            }
        }

        var result = new List<OutputSchemaProperty>();
        foreach (var property in properties.EnumerateObject())
        {
            var description = property.Value.ValueKind == JsonValueKind.Object &&
                              property.Value.TryGetProperty("description", out var descriptionElement) &&
                              descriptionElement.ValueKind == JsonValueKind.String
                ? descriptionElement.GetString()
                : null;

            result.Add(new OutputSchemaProperty(
                property.Name,
                FormatType(property.Value),
                description,
                required.Contains(property.Name)));
        }

        return result;
    }

    private static string FormatType(JsonElement schema)
    {
        if (schema.ValueKind != JsonValueKind.Object)
        {
            return "unknown";
        }

        if (schema.TryGetProperty("$ref", out var reference) && reference.ValueKind == JsonValueKind.String)
        {
            var referenceValue = reference.GetString() ?? string.Empty;
            var name = referenceValue.Split('/').LastOrDefault();
            return string.IsNullOrWhiteSpace(name) ? "object" : name;
        }

        if (schema.TryGetProperty("oneOf", out var oneOf) && oneOf.ValueKind == JsonValueKind.Array)
        {
            return string.Join(" | ", oneOf.EnumerateArray().Select(FormatType).Distinct());
        }

        if (schema.TryGetProperty("anyOf", out var anyOf) && anyOf.ValueKind == JsonValueKind.Array)
        {
            return string.Join(" | ", anyOf.EnumerateArray().Select(FormatType).Distinct());
        }

        if (schema.TryGetProperty("enum", out var enumValues) && enumValues.ValueKind == JsonValueKind.Array)
        {
            var values = enumValues.EnumerateArray()
                .Select(x => x.ValueKind == JsonValueKind.String ? $"\"{x.GetString()}\"" : x.ToString())
                .ToList();

            if (values.Count > 0)
            {
                return $"enum ({string.Join(", ", values)})";
            }
        }

        string? type = null;
        if (schema.TryGetProperty("type", out var typeElement))
        {
            if (typeElement.ValueKind == JsonValueKind.String)
            {
                type = typeElement.GetString();
            }
            else if (typeElement.ValueKind == JsonValueKind.Array)
            {
                type = string.Join(
                    " | ",
                    typeElement.EnumerateArray()
                        .Where(x => x.ValueKind == JsonValueKind.String)
                        .Select(x => x.GetString()));
            }
        }

        if (type == "array" && schema.TryGetProperty("items", out var items))
        {
            type = $"array<{FormatType(items)}>";
        }

        if (!string.IsNullOrWhiteSpace(type) &&
            schema.TryGetProperty("format", out var format) &&
            format.ValueKind == JsonValueKind.String)
        {
            type = $"{type} ({format.GetString()})";
        }

        return string.IsNullOrWhiteSpace(type) ? "object" : type;
    }
}
