namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public static class StripeConstants
    {
        public const string PaymentStripeWebhookSecret = "Payment:Stripe:WebhookSecret";
        public const string PaymentStripeSecretKey = "Payment:Stripe:SecretKey";
        public const string PaymentStripePlan = "Payment:StripePlan";
        public const string MetadataUserID = "UserID";
        public const string MetadataGroupID = "GroupID";
        public const string StatusComplete = "complete";
        public const string HeaderStripeSignature = "Stripe-Signature";
        public const string ModeSubscription = "subscription";
    }
}
