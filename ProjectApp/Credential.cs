using System;

namespace ProjectApp
{
    public class Credential
    {
        public string Website { get; set; }   // for password manager entries
        public string Username { get; set; }
        public string Password { get; set; }

        // Empty constructor (VERY IMPORTANT)
        public Credential() { }

        // Constructor for saving passwords (optional use)
        public Credential(string website, string username, string password)
        {
            Website = website;
            Username = username;
            Password = password;
        }
    }
}