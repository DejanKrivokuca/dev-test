namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public static class Constants
    {
        public static class Payment
        {
            public const string StripePlan = "Payment:StripePlan";

            public static class Stripe
            {
                public const string WebhookSecret = "Payment:Stripe:WebhookSecret";
                public const string SecretKey = "Payment:Stripe:SecretKey";
            }
        }

        public static class Settings
        {
            public static readonly Guid ShowRenderModeKey = new Guid("18cf8e8f-f810-44ba-9b74-7d528d74a8d1");

            public static readonly Guid PlayersCountOnGroupCreateKey = new Guid("A7D4A960-9113-F011-8802-9C6B008FD0FA");

            public static readonly Guid ExtendPlayersCountInGroupKey = new Guid("c0152f8c-7414-f011-8803-9c6b008fd0fa");

            public static readonly Guid StripeGroupSubscriptionKey = new Guid("4E04C5F4-E715-F011-8809-9C6B008FD0FA");

            public static Guid ShowStatiscTabsKey = new Guid("b13ceb16-df36-4056-a910-aa1f4acd84fe");

            public static readonly Guid StripePlanYearlySubscriptionKey = new Guid("A2E0541C-2920-F011-881A-9C6B008FD0FA");

            public const string ON = "ON";
        }

        public static class StripeExtensions
        {
            public static class Metadata
            {
                public const string GroupID = "GroupID";
                public const string UserID = "UserID";
            }

            public static class Mode
            {
                public const string Subscription = "subscription";
            }

            public static class Header
            {
                public const string StripeSignature = "Stripe-Signature";
            }

            public static class Status
            {
                public const string Complete = "complete";
            }
        }
    }
}
