using System.Text.RegularExpressions;
using COMP4300Project2.Data;

namespace COMP4300Project2.Model
{
    /// <summary>
    /// Model class Customer
    /// </summary>
    public class Customer
    {
        private string firstName;
        private string lastName;
        private string phoneNum;
        private string insuranceNum;

        /// <summary>
        /// The first name of the customer
        /// </summary>
        public string FirstName
        {
            get => this.firstName;
            set => this.firstName = value;
        }

        /// <summary>
        /// The last name of the customer
        /// </summary>
        public string LastName
        {
            get => this.lastName;
            set => this.lastName = value;
        }

        /// <summary>
        /// The phone number of the customer
        /// </summary>
        public string PhoneNum
        {
            get => this.phoneNum;
            set => this.phoneNum = value;
        }

        /// <summary>
        /// The insurance number of the customer
        /// </summary>
        public string InsuranceNum
        {
            get => this.insuranceNum;
            set => this.insuranceNum = value;
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="firstName">First name of the customer</param>
        /// <param name="lastName">Last name of the customer</param>
        /// <param name="phoneNum">Customer's phone number</param>
        /// <param name="insNum">Customer's insurance number</param>
        public Customer(string firstName, string lastName, string phoneNum, string insNum)
        {
            if (String.IsNullOrWhiteSpace(firstName) || String.IsNullOrWhiteSpace(lastName))
            {
                throw new InvalidCustomerDataException();
            }

            if (!Regex.IsMatch(phoneNum.ToString(), @"^[0-9]{10}$"))
            {
                throw new InvalidCustomerNumberException();
            }

            if (!Regex.IsMatch(insNum.ToString(), @"^[0-9]{5,12}$"))
            {
                throw new InvalidCustomerNumberException();
            }
            this.firstName = firstName;
            this.lastName = lastName;
            this.phoneNum = phoneNum;
            this.insuranceNum = insNum;
        }
    }
}
