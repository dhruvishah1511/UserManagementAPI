using System.Text.Json.Serialization;

namespace UserManagementAPI.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Admin = 1,
    Manager = 2,
    User = 3
}
