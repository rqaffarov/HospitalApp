using System;
using HospitalApp.DataAccess;
using HospitalApp.Entities;

namespace HospitalApp.Business
{
    public class AuthService
    {
        private UserRepository _userRepo = new UserRepository();

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("İstifadəçi adını daxil edin!");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Şifrəni daxil edin!");

            User user = _userRepo.Login(username.Trim(), password);
            if (user == null)
                throw new Exception("İstifadəçi adı və ya şifrə yanlışdır!");

            return user;
        }
    }
}