using System.Collections.Generic;

namespace Cin7.Tests.Data
{
    public static class ExpectedResults
    {
        public static List<User> GetAllUsersExpectedResult()
        {
            return new List<User>
            {
                new User
                {
                    Id = 1,
                    FirstName = "Tharinda",
                    LastName = "Kushalya"
                },
                new User
                {
                    Id = 3,
                    FirstName = "Samyuktha",
                    LastName = "Vimalanathan"
                },
                new User
                {
                    Id = 4,
                    FirstName = "Pooja",
                    LastName = "Malagala"
                }
            };
        }

        public static User GetUserByIdExpectedResult(int UserId)
        {
            if (UserId == 1)
            {
                return new User
                {
                    Id = 1,
                    FirstName = "Sam",
                    LastName = "Smith"
                };
            }
            return null;
        }

        public static int GetUserDeleteExpectedResult(int UserId)
        {
            return 1;
        }
    }

    public class User 
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }

    public class UserComparer : IEqualityComparer<User>
    {
        public bool Equals(User ExpectedUser, User ActualUser)
        {
            if (ExpectedUser == null && ActualUser == null) { return true; }
            else if (ExpectedUser == null || ActualUser == null) { return false; }
            else if (object.ReferenceEquals(ExpectedUser, ActualUser)) { return true; }

            return ExpectedUser.Id == ActualUser.Id
                && ExpectedUser.FirstName == ActualUser.FirstName
                && ExpectedUser.LastName == ActualUser.LastName;
        }

        public int GetHashCode( User obj)
        {
            return $"{obj.Id}{obj.FirstName}{obj.LastName}".GetHashCode();
        }
    }
}
