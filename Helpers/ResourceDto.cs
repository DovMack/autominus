namespace Autominus.Helpers;

public record ResourceDto<T>(T Resource, IReadOnlyCollection<LinkDto> Links);