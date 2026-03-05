namespace TalkingAppMvp.App.Shared.Application.Providers
{
    public sealed class Pagination
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        private Pagination(int pageNumber, int pageSize) => (PageNumber, PageSize) = (pageNumber, pageSize);
        public static Pagination PaginationRequest(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize > 50 || pageSize < 1) pageSize = 50;
            return new Pagination(pageNumber, pageSize);
        }
    }
}