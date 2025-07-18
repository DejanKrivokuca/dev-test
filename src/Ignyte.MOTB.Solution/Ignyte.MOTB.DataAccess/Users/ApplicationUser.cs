using Ignyte.MOTB.DataAccess.Users.Entities;

namespace Ignyte.MOTB.DataAccess.Users;

public class ApplicationUser : DlgIdentityUser
{
    public Guid TStateProvinceKey { get; set; } = default;
    public Guid TCountryKey { get; set; } = default;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string StreetAddress1 { get; set; } = string.Empty;
    public string StreetAddress2 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ZipPostalCode { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string ActiveRole { get; set; } = string.Empty;
    public bool IsLockedOut { get; set; } = false;
    public bool IsNotAllowed { get; set; } = false;
    public bool RequiresTwoFactor { get; set; } = false;
    public bool Succeeded { get; set; } = false;
    public bool FakeUser { get; set; } = false;
    public bool TermsAccepted { get; set; } = false;
    public DateTime? DateLastAccessed { get; set; } = default;
    public DateTime? DateJoined { get; set; } = default;
    public DateTime? DateCreated { get; set; } = default;
    public DateTime? TStamp { get; set; } = default;
    
}
