namespace CityInfo.Helpers
{
    public static class IQueryableHelpers
    {

        public static IQueryable<T> AppltPaging<T>(this IQueryable<T> query,int pageNumber,int pageSize)
        {
            

            return query.Skip(pageSize * (pageNumber - 1)).Take(pageSize);
        }

    }
}
