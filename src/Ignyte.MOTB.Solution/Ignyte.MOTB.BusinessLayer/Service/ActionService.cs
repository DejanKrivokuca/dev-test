namespace Ignyte.MOTB.BusinessLayer.Service
{
    public class ActionService
    {
        public struct Administrator
        {

        }

        public struct Customer
        {
            public struct TraditionalEntry
            {
                public const string CreateAction = "Can new traditional entry be created?";
                public const string UpdateAction = "Can new traditional entry be updated?";
            }

            public struct FantasyEntry
            {
                public const string CreateAction = "Can new fantasy entry be created?";
                public const string UpdateAction = "Can new fantasy entry be updated?";
            }

            public struct RandomPickEntry
            {
                public const string CreateAction = "Can new random pick entry be created?";
                public const string UpdateAction = "Can new random entry be updated?";
            }
        }

        public struct Public
        {

        }

    }
}
