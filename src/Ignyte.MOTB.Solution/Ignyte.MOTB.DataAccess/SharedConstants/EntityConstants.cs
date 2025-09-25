using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.SharedConstants
{
    public struct EntityConstants()
    {
        public struct SuperAdminUser
        {
            public static Guid Id = Guid.Parse("3269AFAD-4586-EF11-A5E3-48E7DAA03346");
            public static string Username = "Superadmin";
        }

        public struct GameTypes
        {
            public static Guid Fantasy = Guid.Parse("A1B2C3D4-E5F6-4789-ABCD-1234567890AB");
            public static Guid Traditional = Guid.Parse("B2C3D4E5-F6A1-4789-BCDE-2345678901BC");
            public static Guid RandomPick = Guid.Parse("B5FFD4A4-6CC8-4627-AE58-9D895BE0AA79");
        }

        public struct DefaultUsers
        {
            public static Guid DefaultAdmin = Guid.Parse("2D994B14-CAA8-EF11-B183-04421A531159");
            public static Guid DefaultCustomer = Guid.Parse("2E994B14-CAA8-EF11-B183-04421A531159");
        }

        public struct DefaultUserRoles
        {
            public static Guid DefaultAdminRole = Guid.Parse("cb196eef-4795-f011-891e-047f1e001ea6");
            public static Guid DefaultCustomerRole = Guid.Parse("ca196eef-4795-f011-891e-047f1e001ea6");
        }

public struct SystemGroups
        {
            public static Guid SystemGroup = Guid.Parse("dd196eef-4795-f011-891e-047f1e001ea6");
        }
    }
}
