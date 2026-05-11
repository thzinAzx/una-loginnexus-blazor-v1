using LoginNexusBlazorWasm.Models;

namespace LoginNexusBlazorWasm.Services
{
    public class AuthService
    {
        public UserModel? CurrentUser { get; private set; }

        public bool IsAuthenticated => CurrentUser != null;

        public bool Login(string email, string password)
        {
            // Professor
            if (email == "professor@nexus.com" && password == "123")
            {
                CurrentUser = new UserModel
                {
                    Email = email,
                    Name = "Professor Nexus",
                    Role = "Professor"
                };

                return true;
            }

            // Aluno
            if (email == "aluno@nexus.com" && password == "123")
            {
                CurrentUser = new UserModel
                {
                    Email = email,
                    Name = "Aluno Nexus",
                    Role = "Aluno"
                };

                return true;
            }

            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}