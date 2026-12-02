
using System.Text.RegularExpressions;

namespace FixTrack
{
    public static class ValidationHelper
    {
        public static bool IsValidName(string name)
        {
            return Regex.IsMatch(name,
                @"^[\p{L}][\p{L}\p{M} .'-]{1,99}$");
        }

        public static bool IsValidEmail(string email)
        {
            return email.Length <= 150 &&
                Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone,
                @"\A(?:0|\+94)[1-9][0-9]{8}\z");
        }

        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username,
                @"^[a-zA-Z0-9_]{4,50}$");
        }

        public static bool IsValidPassword(string password)
        {
            return Regex.IsMatch(password,
                @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\s])\S{8,128}$");
        }
    }
}
