namespace COMP4300Project2.Data
{
    /// <summary>
    /// Custom exception class used for when the submitted customer data is null or empty
    /// </summary>
    public class InvalidCustomerDataException : Exception
    {
        /// <summary>
        /// Custom exception message
        /// </summary>
        public override string Message => "All customer data fields must be filled out properly before proceeding!";
    }
}
