namespace Ignyte.MOTB.DataAccess.Users
{
    [Serializable]
    public struct UserFetchCriteria
    {
        public string fetchingProperty { get; private set; }
        public UserFetchBy fetchBy { get; private set; }

        public UserFetchCriteria(string fetchingProperty, UserFetchBy fetchBy)
        {
            this.fetchingProperty = fetchingProperty; 
            this.fetchBy = fetchBy;
        }
    }
}
