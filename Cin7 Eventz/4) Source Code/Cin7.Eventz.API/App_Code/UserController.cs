//Author : Tharinda Kaushalya
//Date : 14/10/2024
//Description : Handles API requests for managing Users, including getting, creating, updating, and deleting User data

using Cin7.API;
using Cin7.Eventz.Business;
using Cin7.Eventz.Business.Dtos;
using Cin7.Eventz.Services;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace Cin7.Eventz.API.Controllers
{
    public class UserController : BaseController
    {
        public Response<List<User>> Get()
        {
            return GetResponse(Business.User.Get);
        }

        public Response<User> Get(int Id)
        {
            return GetResponse(() => Business.User.Get(Id));
        }

        [Route("user/signin")]
        [HttpPut]
        public Response<User> SignIn([FromBody] SignInRequest Request)
        {
            if (string.IsNullOrEmpty(Request.Email) || string.IsNullOrEmpty(Request.Password))
            {
                return new Response<User>
                {
                    Success = false,
                    Message = "Email and Password are required"
                };
            }

            return GetResponse(() =>
            {
                User IsSignedIn = Business.User.SignIn(Request);

                if (IsSignedIn == null)
                    throw new Exception("Invalid email or password");

                return IsSignedIn;
            });
        }

        public Response<List<User>> Post([FromBody] User UserSearch)
        {
            return GetResponse(() =>
            {
                Search SearchService = new Search();
                List<User> Users = SearchService.UserSearch(UserSearch);
                return Users;
            });
        }

        public Response<User> Put(int Id, [FromBody] User UserEntity)
        {
            return GetResponse(() =>
            {
                Business.User.Save(Id, UserEntity);
                return UserEntity;
            });
        }

        [Route("user/changepassword")]
        [HttpPut]
        public Response<string> ResetPassword([FromBody] ChangePassword request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword))
            {
                return new Response<string>
                {
                    Success = false,
                    Message = "Email, Current Password, and New Password are required"
                };
            }

            return GetResponse(() =>
            {
                Business.User.ResetPassword(request.Email, request.CurrentPassword, request.NewPassword);

                return "Password reset successful";
            });
        }

        public Response<int> Delete(int Id)
        {
            return GetResponse(() => Business.User.Delete(Id));
        }
    }
}