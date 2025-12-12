
using System.Security.Cryptography.X509Certificates;

namespace Ordering.Domain.ValueObjects
{
    public record Address
    {
        public string FirstName { get; } = default!;
        public string LastName { get; } = default!;
        public string? EmailAddress { get; } = default!;
        public string AddressLine {  get; } = default!;
        public string Country { get; } = default!;
        public string State { get; } = default!;
        public string ZipCode { get; } = default!;

        protected Address()
        {
            
        }

        private Address(string firstName,string lastName,string emailAddress,string addessLine, string country,string state,string zipcode)
        {
            FirstName = firstName;
            LastName = lastName;
            EmailAddress = emailAddress;
            AddressLine = addessLine;
            Country = country;
            State = state;
            ZipCode = zipcode;

        }

        public static Address Of(string firstName, string lastName, string emailAddress, string addessLine, string country, string state, string zipcode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(emailAddress);
            ArgumentException.ThrowIfNullOrWhiteSpace(addessLine);

            return new Address(firstName, lastName, emailAddress, addessLine, country, state, zipcode);
        }
    }
}
