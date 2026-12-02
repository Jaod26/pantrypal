using System;

namespace PantryPal
{
    // Our own exception, thrown when the user's input is not valid
    public class InvalidItemException : Exception
    {
        public InvalidItemException(string message) : base(message)
        {
        }
    }
}
