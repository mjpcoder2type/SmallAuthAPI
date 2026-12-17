// Author : Marlon J Peters
// Email turtlesdontcry@aol.com
// So now we fool around with Authentication and AspNetCore.  
// This is about as basic of an API as you can get...had a lot of fun(and a lot of headache) putting this together

using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Http;

namespace SmallAuthAPI
{
    class Program()
    {
        static void Main(string[] args)
        {

            var ViewBuilder = WebApplication.CreateBuilder(args);
            var BuildApp = ViewBuilder.Build();

            BuildApp.UseDefaultFiles();
            BuildApp.UseStaticFiles();

            const string CorrectUsername = "space";
            const string CorrectPassword = "ghost";

            BuildApp.MapPost("/api/login",(LoginRequest request) =>
            request.Username == CorrectUsername && request.Password == CorrectPassword
            ? Results.Ok()
            : Results.Unauthorized());

            BuildApp.Run();

            
        }
    }
    record LoginRequest(string Username, string Password);
}