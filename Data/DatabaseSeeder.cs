using System;
using System.Collections.Generic;
using System.Linq;
using MaintenanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManagement.Data;

public static class DatabaseSeeder
{
    public static void Initialize(AppDbContext context)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if data already exists
        if (context.Users.Any())
        {
            return; // Database has been seeded
        }

        // Seed Properties
        var properties = new List<Property>
        {
            new Property { UnitNumber = "101", BuildingNumber = "A", Floor = 1 },
            new Property { UnitNumber = "102", BuildingNumber = "A", Floor = 1 },
            new Property { UnitNumber = "201", BuildingNumber = "A", Floor = 2 },
            new Property { UnitNumber = "202", BuildingNumber = "A", Floor = 2 },
            new Property { UnitNumber = "301", BuildingNumber = "B", Floor = 3 }
        };
        context.Properties.AddRange(properties);
        context.SaveChanges();

        // Seed Maintenance Categories
        var categories = new List<MaintenanceCategory>
        {
            new MaintenanceCategory { Name = "Plumbing", Description = "Water pipes, leaks, drains" },
            new MaintenanceCategory { Name = "Electrical", Description = "Wiring, outlets, lighting" },
            new MaintenanceCategory { Name = "HVAC", Description = "Heating, ventilation, air conditioning" },
            new MaintenanceCategory { Name = "Appliances", Description = "Kitchen and laundry appliances" },
            new MaintenanceCategory { Name = "General", Description = "Other maintenance issues" }
        };
        context.MaintenanceCategories.AddRange(categories);
        context.SaveChanges();

        // Seed Users (using simple password hashing for demo - in production use proper password hashing)
        var users = new List<User>
        {
            new User
            {
                Username = "admin",
                Email = "admin@maintenance.com",
                PasswordHash = HashPassword("admin123"),
                Role = UserRole.Admin,
                FullName = "Admin User",
                PhoneNumber = "555-0001"
            },
            new User
            {
                Username = "manager",
                Email = "manager@maintenance.com",
                PasswordHash = HashPassword("manager123"),
                Role = UserRole.Manager,
                FullName = "John Manager",
                PhoneNumber = "555-0002"
            },
            new User
            {
                Username = "worker",
                Email = "worker@maintenance.com",
                PasswordHash = HashPassword("worker123"),
                Role = UserRole.Worker,
                FullName = "Bob Worker",
                PhoneNumber = "555-0003"
            },
            new User
            {
                Username = "resident",
                Email = "resident@maintenance.com",
                PasswordHash = HashPassword("resident123"),
                Role = UserRole.Resident,
                FullName = "Alice Resident",
                PhoneNumber = "555-0004",
                PropertyId = 1 // Assigned to property 101
            }
        };
        context.Users.AddRange(users);
        context.SaveChanges();

        Console.WriteLine("Database seeded successfully!");
        Console.WriteLine("Test accounts created:");
        Console.WriteLine("  Admin: admin / admin123");
        Console.WriteLine("  Manager: manager / manager123");
        Console.WriteLine("  Worker: worker / worker123");
        Console.WriteLine("  Resident: resident / resident123");
    }

    // Simple password hashing (for demo purposes only - use proper hashing in production)
    private static string HashPassword(string password)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
