using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Carvixx.Data;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Sign up and sign in (Part 2). The team's User model has no username, so the email address is
    // the login name. The password is only ever kept as a SHA-256 hash, in User.Password.
    public class AuthManager
    {
        private readonly List<User> users;

        public AuthManager(List<User> users)
        {
            this.users = users ?? new List<User>();
            UpgradePlainPasswords();
        }

        // The team's SeedData ships one demo account with a plain password ("123456"). It is turned
        // into a hash once here, so Login only ever compares hashes.
        private void UpgradePlainPasswords()
        {
            foreach (User user in users)
                if (!string.IsNullOrEmpty(user.Password) && user.Password.Length != 64)
                    user.Password = HashPassword(user.Password);
        }

        public List<User> All
        {
            get { return users; }
        }

        // The repo keeps the signed-in user in Session, so the whole app reads the same one.
        public User? CurrentUser
        {
            get { return Session.CurrentUser; }
        }

        public static string HashPassword(string password)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? ""));
            return Convert.ToHexString(hash);
        }

        public User? FindByEmail(string email)
        {
            email = (email ?? "").Trim();

            foreach (User user in users)
                if (string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
                    return user;

            return null;
        }

        public bool EmailExists(string email)
        {
            return FindByEmail(email) != null;
        }

        // Returns null when the account was created, otherwise the message to show on the form.
        public string? Register(string name, string email, string phone, string password, string confirm)
        {
            name = (name ?? "").Trim();
            email = (email ?? "").Trim();
            phone = (phone ?? "").Trim();
            password = password ?? "";
            confirm = confirm ?? "";

            if (name.Length < 3) return "Enter your full name (at least 3 letters).";

            int at = email.IndexOf('@');
            if (at <= 0 || at == email.Length - 1 || !email.Substring(at + 1).Contains('.'))
                return "Enter a valid email address.";

            if (EmailExists(email))
                return "This email is already registered. Log in instead, or use another email.";

            if (phone.Count(char.IsDigit) < 8) return "Enter a valid phone number.";
            if (password.Length < 6) return "The password must be at least 6 characters.";
            if (password != confirm) return "The two passwords do not match.";

            User user = new User
            {
                Id = IdGenerator.GenerateId(users, u => u.Id),
                Name = name,
                Email = email,
                Password = HashPassword(password),
                PhoneNumber = phone
            };

            users.Add(user);
            Session.CurrentUser = user;
            AppState.Save();
            return null;
        }

        // Returns null when the sign in worked, otherwise the message to show on the form.
        public string? Login(string email, string password)
        {
            email = (email ?? "").Trim();

            if (email.Length == 0) return "Enter your email.";
            if ((password ?? "").Length == 0) return "Enter your password.";

            User? user = FindByEmail(email);
            if (user == null) return "No account with this email. Sign up first.";
            if (user.Password != HashPassword(password)) return "Wrong password. Try again.";

            Session.CurrentUser = user;
            AppState.Save();
            return null;
        }

        public void SignOut()
        {
            Session.CurrentUser = null;
            AppState.Save();
        }
    }
}
