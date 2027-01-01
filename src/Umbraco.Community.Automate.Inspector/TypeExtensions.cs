namespace Umbraco.Community.Automate.Inspector;

public static class TypeExtensions
{
    public static string GetTypeName(this Type? type)
    {
        if (type == null)
        {
            return string.Empty;
        }

        // Handle nullable types
        var nullableType = Nullable.GetUnderlyingType(type);
        if (nullableType != null)
        {
            return nullableType.GetTypeName() + "?";
        }

        // Handle generic types
        if (type.IsGenericType)
        {
            var genericTypeName = type.Name.Split('`')[0];
            var typeArgs = type.GetGenericArguments();
            var typeArgsNames = typeArgs.Select(GetTypeName).ToArray();
            return $"{genericTypeName}<{string.Join(", ", typeArgsNames)}>";
        }

        return type.Name;
    }
}
