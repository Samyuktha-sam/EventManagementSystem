using Cin7.Eventz.Business;
using System;
using System.Collections.Generic;

namespace Cin7.Tests.API.ExpectedResults
{
    public class UserExpectedResult
    {
        #region " Feilds "

        public static List<User> Users = new List<User>()
        {
            new User()
            {
                Id = 1,
                FirstName = "Tharinda",
                LastName = "Kushalya",
                Email = "tharinda.amarasena @cin7.com",
                Password = "1234",
                GroupId = 1,
                DateCreated = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserCreated = 1,
                DateModified = Convert.ToDateTime("2024-10-10 10:30:00.000"),
                UserModified = 1
            },

            new User()
            {
                Id = 3,
                FirstName = "Samyuktha",
                LastName = "Vimalanathan",
                Email = "samyuktha.vimalanathan @cin7.com",
                Password = "1234",
                GroupId = 2,
                DateCreated = Convert.ToDateTime("2024-10-10 14:13:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            },

            new User()
            {
                Id = 4,
                FirstName = "Pooja",
                LastName = "Malagala",
                Email = "pooja.malagala @cin7.com",
                Password = "9876",
                GroupId = 2,
                DateCreated = Convert.ToDateTime("2024-10-14 13:05:00.000"),
                UserCreated = 1,
                DateModified = null,
                UserModified = null
            },            
        };

        #endregion
    }
}