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
            public static readonly Guid StripePlanYearlySubscriptionKey = new Guid("A2E0541C-2920-F011-881A-9C6B008FD0FA");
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
