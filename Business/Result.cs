using Database.Context;

namespace Business
{
    public class Result
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "Successful";
        public object? Data { get; set; }
        public Result()
        { }
        public Result(bool Success, string Message, object? Data = null)
        {
            this.Success = Success;
            this.Message = Message;
            this.Data = Data;
        }
        public static Result DBCommit(JobPortalContext jobPortalContext, string Message, string? FailedMessage = null, object? Data = null)
        {
            try
            {
                jobPortalContext.SaveChanges();
                return new Result(true, Message, Data);
            }
            catch (Exception ex)
            {
                return new Result(false, FailedMessage ?? ex.Message);
            }
        }

    }
}