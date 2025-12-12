namespace autominus.DTOs;

// Marke DTOs
public record MarkeDto(int Id, string Name, string Description, DateTime LastModified);
public record CreateMarkeDto(string Name, string Description);
public record UpdateMarkeDto(string Description);

// Modelis DTOs
public record ModelisDto(int Id, string Name, string Description, DateTime LastModified);
public record CreateModelisDto(string Name, string Description);
public record UpdateModelisDto(string Description);

// Masina DTOs
public record MasinaDto(int Id, string Name, string Description, DateTime Created, decimal Price, string? Images, string? UserId);
public record CreateMasinosDto(string Name, string Description, decimal Price, string? Images);
public record UpdateMasinosDto(string? Description, decimal? Price);

// Telefonas DTOs
public record TelefonasDto(int Id, string PhoneNumber, string? UserId);
public record CreateTelefonasDto(string PhoneNumber);
public record UpdateTelefonasDto(string PhoneNumber);

// Paskyra DTOs
public record PaskyraDto(int Id, string Name, string Email, string PhoneNumber, string? UserId);
public record CreatePaskyraDto(string Name, string Email, int TelefonasId);
public record UpdatePaskyraDto(string? Name, string? Email);

// TelefonasMasina DTOs
public record AddTelefonasToMasinaDto(int? TelefonasId, string? PhoneNumber);

