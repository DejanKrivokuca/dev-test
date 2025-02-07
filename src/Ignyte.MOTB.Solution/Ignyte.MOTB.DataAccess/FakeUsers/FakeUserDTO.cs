using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FakeUsers
{
    public class FakeUserDTO: BaseDTO
    {
        public Guid Key { get; set; }

        [Required] [StringLength(50)] public string FirstName { get; set; } = string.Empty;

        [Required] [StringLength(50)] public string LastName { get; set; } = string.Empty;

        [Required] [StringLength(50)] public string Username { get; set; } = string.Empty;

        [Required] [StringLength(50)] public string Email { get; set; } = string.Empty;

        [Required] [StringLength(150)] public string StreetAddress1 { get; set; } = string.Empty;

        [Required] [StringLength(150)] public string StreetAddress2 { get; set; } = string.Empty;

        [Required] [StringLength(64)] public string City { get; set; } = string.Empty;

        [Required] [StringLength(16)] public string ZipPostalCode { get; set; } = string.Empty;
    }
}

