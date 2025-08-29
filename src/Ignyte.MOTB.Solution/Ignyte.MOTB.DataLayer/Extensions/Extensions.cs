using Ignyte.MOTB.DataLayer.Other;

namespace Ignyte.MOTB.DataLayer.Extensions
{
    public static class Extensions
    {
        public static string ToSqlString(this DateTime dateTime)
        {
            return dateTime.ToString(SQLConstants.DateTimePattern);
        }
    }
}
