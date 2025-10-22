using System;
using Microsoft.EntityFrameworkCore;
using EFCoreOneToOneDemo.Models;

namespace EFCoreOneToOneDemo
{
    class Program
    {
        static void Main()
        {
            using var context = new AppDbContext();

            // Create database if it doesn't exist
            context.Database.EnsureCreated();

            // Add sample data
            var user = new User
            {
                Name = "John Doe",
                UserProfile = new UserProfile
                {
                    Address = "123 Main Street"
                }
            };

            context.Users.Add(user);
            context.SaveChanges();

            var user1 = new User
            {
                Name = "Ram",
                UserProfile = new UserProfile
                {
                    Address = "Old Street"
                }
            };

            context.Users.Add(user1);
            context.SaveChanges();

            // Fetch data
            var savedUser = context.Users
                                   .Include(u => u.UserProfile)
                                   .FirstOrDefault();

            Console.WriteLine($"User: {savedUser.Name}, Address: {savedUser.UserProfile.Address}");
        }
    }
}
