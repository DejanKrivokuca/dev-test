using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public static class Constants
    {
        public static class UserType
        {
            public static class Name
            {
                public const string All = "All";
                public const string Real = "Real user";
                public const string Fake = "Fake user";
            }

            public static class Value
            {
                public const string All = "All";
                public const string Real = "0";
                public const string Fake = "1";
            }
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

        public static class Group
        {
            public static class Type
            {

                public const string All = "All";
                public const string Public = "Public";
                public const string Private = "Private";
            }
        }

        public static class TeamLogos
        {
            public const string Default = "assets/images/teams/team-unknown-logo.png";
            public const string Path = "assets/images/teams/";
        }

        public static class RoundNames
        {
            public const string Final = "Final";
            public const string SemiFinals = "Semi-finals";
            public const string QuarterFinals = "Quarter-finals";

            // Defined as constants for numbered rounds
            public const string RoundOf16 = "Round of 16";
            public const string RoundOf32 = "Round of 32";
            public const string RoundOf64 = "Round of 64";
            public const string RoundOf128 = "Round of 128";
            public const string RoundOf256 = "Round of 256";
            public const string RoundOf512 = "Round of 512";
            public const string RoundOf1024 = "Round of 1024";

            public const string Unknown = "Unknown Round";

            public static string GetRoundName(int round)
            {
                return round switch
                {
                    16 => "Round of 16",
                    32 => "Round of 32",
                    64 => "Round of 64",
                    128 => "Round of 128",
                    256 => "Round of 256",
                    512 => "Round of 512",
                    1024 => "Round of 1024",
                    _ => "Unknown Round"
                };
            }
        }

        public static class Payment
        {
            public static class Stripe
            {
                public const string WebhookSecret = "Payment:Stripe:WebhookSecret";
                public const string SecretKey = "Payment:Stripe:SecretKey";
            }
        }

        public static class Settings
        {
            public static readonly Guid ShowStatisticTabsKey = new Guid("b13ceb16-df36-4056-a910-aa1f4acd84fe");
            public static readonly Guid ShowRenderModeKey = new Guid("18cf8e8f-f810-44ba-9b74-7d528d74a8d1");
            public static readonly Guid GroupMaxFreeMembersKey = new Guid("29D74E0F-3F24-F011-8820-9C6B008FD0FA");
            public static readonly Guid GroupMaxStandardSubscriptionMembersKey = new Guid("A7D4A960-9113-F011-8802-9C6B008FD0FA");
            public static readonly Guid GroupMaxExtendedSubscriptionMembersKey = new Guid("c0152f8c-7414-f011-8803-9c6b008fd0fa");
            public static readonly Guid StripePlanExtendedYearlySubscriptionKey = new Guid("A2E0541C-2920-F011-881A-9C6B008FD0FA");
            public static readonly Guid StripePlanStandardYearlySubscriptionKey = new Guid("4a1745ff-2025-f011-8821-9c6b008fd0fa");
            public static readonly Guid StripePlanStandardPerTournamentFeeKey = new Guid("7a2eb294-953f-f011-885b-2c9c5897fcd6");
            public static readonly Guid StripePlanCurrentCurrencyKey = new Guid("7E253EA1-612A-F011-882D-9C6B008FD0FA");
            public static readonly Guid BracketModeKey = new Guid("44F717F7-7C40-46EA-A77A-EF68469753A6");

            public const string ON = "ON";
            public const string HTML = "HTML";
            public const string SVG = "SVG";
        }

        public struct GameTypes
        {
            public static Guid Fantasy = Guid.Parse("A1B2C3D4-E5F6-4789-ABCD-1234567890AB");
            public static Guid Traditional = Guid.Parse("B2C3D4E5-F6A1-4789-BCDE-2345678901BC");
            public static Guid RandomPick = Guid.Parse("B5FFD4A4-6CC8-4627-AE58-9D895BE0AA79");
        }

        public static class StripeExtensions
        {
            public const string StripePlanNotAvailable = "N/A";
            public static class Metadata
            {
                public const string GroupIDKey = "GroupID";
                public const string GroupName = "GroupName";
                public const string ShortGroupName = "ShortGroupName";
                public const string UserIDKey = "UserID";
                public const string TournamentIDListKey = "TournamentIDList";
                public const string TournamentIDKey = "TournamentID";
                public const string TGameTypeKey = "TGameTypeKey";
                public const string MaxEntriesPerPlayer = "MaxEntriesPerPlayer";
                public const string SubscriptionTypeKey = "Type";
                public const string PaymentTypeKey = "PaymentType";
                public const string GroupOperation = "GroupOperation";
            }

            public static class Currency
            {
                public const string SignNotAvailable = "N/A";
                public const string ISONotAvailable = "N/A";
                public const string SignPlaceHolder = "$";
                public const string ISOPlaceHolder = "USD";
                public const string USD = "$";
                public const string EUR = "�";
            }

            public static class Type
            {
                public const string None = "none";
                public const string Free = "free";
                public const string Standard = "standard";
                public const string Extended = "extended";
                public const string PerTournamentFee = "perTournamentFee";
            }

            public static class Mode
            {
                public const string Subscription = "subscription";
                public const string Payment = "payment";
            }

            public static class Object
            {
                public const string SubscriptionItem = "subscription_item";
            }


            public static class Header
            {
                public const string StripeSignature = "Stripe-Signature";
            }

            public static class Status
            {
                public const string Complete = "complete";
            }

            public static class GroupOperations
            {
                public const int Edit = 1;
                public const int Create = 2;
            }
        }

        public static class Localization
        {
            public const string CookieName = ".MOTB.Culture";
        }

        public struct Banners 
        {
            public static string DefaultBannerImage = "default/Default-Banner.jpg";
            public static string DefaultBannerCSSClass = "default-banner";
        }
    }
}
