namespace Movie.Core.DomainContracts;

// Det som tjänsterna behöver veta om en användare, utan att känna till Identity.
public record UserAccount(string Id, string Email, string? FullName, IReadOnlyList<string> Roles);
