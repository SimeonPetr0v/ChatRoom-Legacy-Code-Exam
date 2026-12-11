namespace ChatRoom.Services.Results
{
    public class ServiceResult
    {
        protected ServiceResult(ServiceResultStatus status, string? error)
        {
            this.Status = status;
            this.Error = error;
        }

        public ServiceResultStatus Status { get; }

        public string? Error { get; }

        public bool Succeeded => this.Status == ServiceResultStatus.Success;

        public static ServiceResult Success() => new(ServiceResultStatus.Success, null);

        public static ServiceResult NotFound(string error) => new(ServiceResultStatus.NotFound, error);

        public static ServiceResult Forbidden(string error) => new(ServiceResultStatus.Forbidden, error);

        public static ServiceResult Invalid(string error) => new(ServiceResultStatus.Invalid, error);
    }
}
