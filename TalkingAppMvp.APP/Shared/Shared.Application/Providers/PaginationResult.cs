
namespace TalkingAppMvp.App.Shared.Application.Providers
{
    public sealed class PaginationResult<T>
    {
        public List<T> Datas { get; private set; } = new();
        public bool HasNext { get; set; }
        public int TotalCount { get; set; }
        public int TotalPage { get; set; }

        private PaginationResult(List<T> datas, bool hasNext, int totalCount = 0, int totalPage = 0)
        {
            Datas = datas;
            HasNext = hasNext;
            TotalCount = totalCount;
            TotalPage = totalPage;
        }
        public static PaginationResult<T> CreateResponse(List<T> datas, Pagination pagination,
        int totalCount = 0)
        {
            bool next = totalCount > pagination.PageNumber * pagination.PageSize;
            int totalPage = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);
            return new PaginationResult<T>(datas, next, totalCount, totalPage);
        }
    }
}