namespace COMP4300Project2.Data
{
    /// <summary>
    /// Custom exception class used for when the provided customer phone number OR insurance number is not an integer or is not 10 characters
    /// </summary>
    public class InvalidCustomerNumberException : Exception
    {
        /// <summary>
        /// Custom exception message
        /// </summary>
        public override string Message => "The phone number or insurance number must be a number only or 10 digits long!";
    }
}
