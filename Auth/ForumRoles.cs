namespace Auth;
public static class ForumRoles
{
    public const string ForumUser = nameof(ForumUser);
    public const string ForumAdmin = nameof(ForumAdmin);
    public const string Guest = nameof(Guest);
    public static readonly IReadOnlyCollection<string> AllRoles = new[] { ForumUser, ForumAdmin, Guest };
}