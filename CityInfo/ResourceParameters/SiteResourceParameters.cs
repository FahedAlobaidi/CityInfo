namespace CityInfo.ResourceParameters
{
    public class SiteResourceParameters
    {
        const int maxPageSized= 20;

        public string? SearchQuery { get; set; }

        public string? Name { get; set; }

        public int PageNumber { get; set; }

        private int _pageSize = 10;

        public int PageSize {
            get => _pageSize;
            set => _pageSize= (value > maxPageSized) ? _pageSize : value;
        }
    }
}
