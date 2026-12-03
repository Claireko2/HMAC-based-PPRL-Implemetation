using MVP_1B2.Models;

namespace MVP_1B2.Services
{
    public interface IPprlTokenService
    {
        PprlTokenRecord CreateTokens(
            string sourceSystem,
            Guid sourceRecordId,
            string? name,
            string? email,
            string? phoneNumber,
            DateTime? dateOfBirth);
    }
}