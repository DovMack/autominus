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
public record MasinaDto(int Id, string Name, string Description, DateTime Created, decimal Price);
public record CreateMasinosDto(string Name, string Description, decimal Price);
public record UpdateMasinosDto(string? Description, decimal? Price);
