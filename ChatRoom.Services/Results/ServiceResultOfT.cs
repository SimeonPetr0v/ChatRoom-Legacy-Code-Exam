namespace ChatRoom.Services.Results
{
    public sealed class ServiceResult<T> : ServiceResult
    {
        private ServiceResult(ServiceResultStatus status, T? value, string? error)
            : base(status, error)
        {
            this.Value = value;
        }

        public T? Value { get; }

        public static ServiceResult<T> Success(T value) => new(ServiceResultStatus.Success, value, null);

        public static new ServiceResult<T> NotFound(string error) => new(ServiceResultStatus.NotFound, default, error);

        public static ServiceResult<T> Failure(ServiceResult failure)
        {
            if (failure.Succeeded)
            {
                throw new ArgumentException("A successful result cannot be converted to a failure.", nameof(failure));
            }

            return new(failure.Status, default, failure.Error);
        }

        public static new ServiceResult<T> Forbidden(string error) => new(ServiceResultStatus.Forbidden, default, error);
    }
}
