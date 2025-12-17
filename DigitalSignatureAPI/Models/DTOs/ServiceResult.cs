namespace DigitalSignatureAPI.Models.DTOs
{
    /// <summary>
    /// ✅ Generic wrapper cho tất cả API responses
    /// </summary>
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; }

        public ServiceResult()
        {
            Errors = new List<string>();
        }

        /// <summary>
        /// ✅ Tạo response thành công
        /// </summary>
        public static ServiceResult<T> SuccessResult(T data, string message = null)
        {
            return new ServiceResult<T>
            {
                Success = true,
                Data = data,
                Message = message ?? "Thao tác thành công",
                Errors = new List<string>()
            };
        }

        /// <summary>
        /// ✅ Tạo response thất bại với 1 lỗi
        /// </summary>
        public static ServiceResult<T> FailureResult(string error)
        {
            return new ServiceResult<T>
            {
                Success = false,
                Message = "Thao tác thất bại",
                Data = default(T),
                Errors = new List<string> { error }
            };
        }

        /// <summary>
        /// ✅ Tạo response thất bại với nhiều lỗi
        /// </summary>
        public static ServiceResult<T> FailureResult(List<string> errors)
        {
            return new ServiceResult<T>
            {
                Success = false,
                Message = "Thao tác thất bại",
                Data = default(T),
                Errors = errors ?? new List<string>()
            };
        }

        /// <summary>
        /// ✅ Tạo response thất bại với message tùy chỉnh
        /// </summary>
        public static ServiceResult<T> FailureResult(string message, List<string> errors)
        {
            return new ServiceResult<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = errors ?? new List<string>()
            };
        }
    }

    /// <summary>
    /// ✅ Wrapper cho danh sách phân trang
    /// </summary>
    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;

        public PagedResult()
        {
            Items = new List<T>();
        }
    }
}