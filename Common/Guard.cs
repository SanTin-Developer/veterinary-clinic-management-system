namespace VeterinaryClinicManagementSystem.Common;

public static class Guard
{
    public static string Required(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BadRequestException($"{fieldName} is required.");
        }

        return value.Trim();
    }

    public static string? Optional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static void That(bool condition, string message)
    {
        if (!condition)
        {
            throw new BadRequestException(message);
        }
    }
}
