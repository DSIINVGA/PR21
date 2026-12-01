using System;
using System.Text.RegularExpressions;

namespace StudentsApp
{
    public static class StudentValidator
    {
        public static bool IsValidFullName(string fullName)
        {
            return !string.IsNullOrWhiteSpace(fullName) && fullName.Trim().Length >= 2;
        }

        public static bool IsValidGroup(string groupName)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return false;
            return Regex.IsMatch(groupName.Trim(), @"^[A-Za-zА-Яа-я0-9\-]{3,20}$");
        }
    }
}
