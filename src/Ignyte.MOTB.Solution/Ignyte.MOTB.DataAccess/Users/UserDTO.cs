using Ignyte.MOTB.DataAccess.SharedModels;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Ignyte.MOTB.DataAccess.Users
{
    public class UserDTO: BaseDTO
    {
        // Identity
        public Guid? Id { get; set; } = default;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; } = false;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool PhoneNumberConfirmed { get; set; } = false;
        public bool TwoFactorEnabled { get; set; } = false;
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string ActiveRole { get; set; } = string.Empty;
        public bool IsLockedOut { get; set; } = false;
        public bool IsNotAllowed { get; set; } = false;
        public bool RequiresTwoFactor { get; set; } = false;
        public bool Succeeded { get; set; } = false;
        public bool FakeUser { get; set; } = false;
        public bool TermsAccepted { get; set; } = false;

        // General data
        public Guid TStateProvinceKey { get; set; } = default;
        public Guid TCountryKey { get; set; } = default;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string StreetAddress1 { get; set; } = string.Empty;
        public string StreetAddress2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string ZipPostalCode { get; set; } = string.Empty;
        public DateTime? DateLastAccessed { get; set; } = default;
        public DateTime? DateJoined { get; set; } = default;

        // Tournament participation
        public string Tournaments { get; set; } = string.Empty;
    }
}
