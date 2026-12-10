namespace API_Afiliaciones.Application.Interface
{
    using API_Afiliaciones.Domain.DTOs;

    public interface IAgenteApplication
    {
        Task<AgenteResponse> PreguntarAsync(AgenteRequest request, CancellationToken cancellationToken = default);
    }
}
