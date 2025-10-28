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

        public struct Sports
        {
            public static Guid Baseball = Guid.Parse("B8D8FB3B-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Basketball = Guid.Parse("B9D8FB3B-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Football = Guid.Parse("B5D8FB3B-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Hockey = Guid.Parse("BAD8FB3B-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Soccer = Guid.Parse("B6D8FB3B-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Tennis = Guid.Parse("1CFED655-FA08-4342-8BE9-D107A8399D27");
            public static Guid Volleyball = Guid.Parse("B7D8FB3B-0E9D-EF11-8018-A85E4517B8D3");
        }

        public struct BracketSizes
        {
            public static Guid Size4 = Guid.Parse("0E60BBBB-13CE-43DA-BE86-A36ECE1E381B");
            public static Guid Size8 = Guid.Parse("E04EBB21-60AA-4105-94D7-A12C3A80EEAD");
            public static Guid Size12 = Guid.Parse("2F839654-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Size16 = Guid.Parse("D604DD0B-88FD-4C5A-9BC6-EE86BBC84784");
            public static Guid Size32 = Guid.Parse("3A3AC833-DE87-4971-B9CB-4D42C8F2CE9B");
            public static Guid Size64 = Guid.Parse("30839654-0E9D-EF11-8018-A85E4517B8D3");
            public static Guid Size128 = Guid.Parse("22321503-F5F2-468F-B307-A0BF6789B14A");
        }

        public struct StripePlans
        {
            public static Guid ExtendedSubscription = Guid.Parse("BB11318C-531D-F011-8814-9C6B008FD0FA");
            public static Guid StandardPerTournamentFee = Guid.Parse("9D081A1C-A43F-F011-885B-2C9C5897FCD6");
            public static Guid StandardSubscription = Guid.Parse("B57BB1AA-2025-F011-8821-9C6B008FD0FA");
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

        public static class Entry
        {
            public static class Type
            {

                public const string All = "All";
                public const string Traditional = "TraditionalEntry";
                public const string Fantasy = "FantasyEntry";
                public const string RandomPick = "RandomPickEntry";
            }
            public static class Name
            {
                public const string Traditional = "Traditional";
                public const string Fantasy = "Fantasy";
                public const string RandomPick = "Random Pick";
            }
        }

    }
}
