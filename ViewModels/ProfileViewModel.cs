
using System.ComponentModel;
using System.Windows.Input;
using MauiApp3.Models;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MauiApp3.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private UserProfile _user;

        public UserProfile User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }

        public string Name
        {
            get => User.Name;
            set
            {
                if (User.Name != value)
                {
                    User.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public int Age
        {
            get => User.Age;
            set
            {
                if (User.Age != value)
                {
                    User.Age = value;
                    OnPropertyChanged(nameof(Age));
                }
            }
        }

        public string Description
        {
            get => User.Description;
            set
            {
                if (User.Description != value)
                {
                    User.Description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string ImageUrl
        {
            get => User.ImageUrl;
            set
            {
                if (User.ImageUrl != value)
                {
                    User.ImageUrl = value;
                    OnPropertyChanged(nameof(ImageUrl));
                }
            }
        }

        public ICommand SaveCommand { get; }

        public ProfileViewModel()
        {
            User = new UserProfile
            {
                Name = "Bautista Vera",
                Age = 21,
                Description = "Estudiante de informática",
                ImageUrl = "bautista.png"
            };

            SaveCommand = new Command(async () => await SaveProfile());
        }

        private async Task SaveProfile()
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(Name))
            {
                await App.Current.MainPage.DisplayAlert("Error", "El nombre no puede estar vacío", "OK");
                return;
            }

            if (Age <= 0)
            {
                await App.Current.MainPage.DisplayAlert("Error", "La edad debe ser mayor a 0", "OK");
                return;
            }

            // Crear diccionario de parámetros
            var navigationParameters = new Dictionary<string, object>
            {
                { "name", Name },
                { "age", Age },
                { "description", Description },
                { "imageUrl", ImageUrl }
            };

            // Navegar a DetailPage
            await Shell.Current.GoToAsync(nameof(DetailPage), navigationParameters);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
