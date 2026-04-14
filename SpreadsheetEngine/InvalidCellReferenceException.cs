namespace SpreadsheetEngine
{
    public class InvalidCellReferenceException : Exception
    {
        public InvalidCellReferenceException() { }
        public InvalidCellReferenceException(string message)
        : base(message) { }
        public InvalidCellReferenceException(string message,
        Exception inner) : base(message, inner) { }
    }
}
