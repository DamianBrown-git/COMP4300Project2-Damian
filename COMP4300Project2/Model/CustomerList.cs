namespace COMP4300Project2.Model
{
    /// <summary>
    /// Model class CustomerList, used to store a static list of customers to be accessed from anywhere in the application
    /// </summary>
    public static class CustomerList
    {
        public static List<Customer> Customers = new();

        /// <summary>
        /// Adds a customers to the list of customers
        /// </summary>
        /// <param name="obj">The customer object to add</param>
        public static void AddToList(Customer obj)
        {
            Customers.Add(obj);
        }
        public static void RemoveFromList(Customer obj)
        {
            Customers.Remove(obj);
        }

        /// <summary>
        /// Clears the list of customers
        /// </summary>
        public static void ResetList()
        {
            Customers.Clear();
        }
    }
}
