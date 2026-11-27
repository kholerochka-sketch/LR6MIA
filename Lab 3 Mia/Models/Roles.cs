namespace LR_3.Models;

[Flags]
public enum Roles
{
    None = 0,
    User = 1 << 0, // 1
    Admin = 1 << 1  // 2
}