namespace Sprint3.DTOs.Response;

public record AlunoResponse(
    int Id,
    string Nome,
    string Email,
    List<double> Notas,
    double Media,
    string Situacao
);
