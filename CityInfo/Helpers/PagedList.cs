using Microsoft.EntityFrameworkCore;

namespace CityInfo.Helpers
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; } = new List<T>();

        public int PageNumber  { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages { get; set; }

        public bool HasNext => (PageNumber < TotalPages);

        public bool HasPrevious => (PageNumber > 1);

        public PagedList(List<T> items,int pageNumber,int pageSize,int totalItems)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            Items = items ;
        }

        public static async Task<PagedList<T>>CreatePaginationAsync(IQueryable<T> source ,int pageNumber,int pageSize)
        {
            pageNumber = 1;//its like the default value but i didnt write it in the parameter bcs i had to change the position to the end and i have to change every place that i call it so i add this
            var totalItems = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            var pagedList= new PagedList<T>(items, pageNumber, pageSize, totalItems);

            return pagedList;
        }
    }
}
