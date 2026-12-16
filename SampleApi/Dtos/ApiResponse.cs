namespace LibraryApi.Dtos;

public record ApiResponse(string ErrorMessage, int Code, object? Data);