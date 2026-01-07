namespace HireLinkAPI.Exceptions
{
    public class EmailSendException : AppException
    {
        public EmailSendException(string message) : base(message, 500) { }

        public EmailSendException(string message, Exception innerException)
            : base(message, 500, innerException) { }
    }
}