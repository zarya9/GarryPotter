using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GirriPideras.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace GirriPideras.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string errorMessage;

        [RelayCommand]
        public async Task<bool> TryLoginAsync()
        {
            ErrorMessage = string.Empty;

            Username = Username?.Trim() ?? string.Empty;
            Password = Password?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите логин и пароль";
                return false;
            }

            try
            {
                var login = await App.DbContext.Logins
                    .Include(l => l.User)
                    .FirstOrDefaultAsync(l => l.Login1 == Username && l.Password == Password);

                if (login == null)
                {
                    ErrorMessage = "Неверный логин или пароль";
                    return false;
                }

                if (login.User == null)
                {
                    ErrorMessage = "Пользователь не найден для этого логина";
                    return false;
                }

                App.CurrentUser = login.User;
                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка подключения к базе данных: {ex.Message}";
                return false;
            }
        }
    }
}

