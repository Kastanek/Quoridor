namespace Common
{
    /// <summary>
    /// Message that is used for client and server communication
    /// </summary>
    public class TransferMessage
    {
        /// <summary>
        /// Type of the message
        /// </summary>
        public TransferType Type { get; set; }

        /// <summary>
        /// Message data
        /// </summary>
        public string? Data { get; set; }
    }
}