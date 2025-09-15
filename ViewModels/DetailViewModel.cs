using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MauiApp3.ViewModels
{
    [INotifyPropertyChanged]
    public partial class DetailViewModel : IQueryAttributable
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private int age;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string imageUrl;

        public string? Name { get; private set; }
        public int Age { get; private set; }
        public string? Description { get; private set; }
        public string? ImageUrl { get; private set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            Name = query.ContainsKey("name") ? query["name"]?.ToString() : "Desconocido";
            Age = query.ContainsKey("age") ? Convert.ToInt32(query["age"]) : 0;
            Description = query.ContainsKey("description") ? query["description"]?.ToString() : "Sin descripción";
            ImageUrl = query.ContainsKey("imageUrl") ? query["imageUrl"]?.ToString() : "profile_placeholder.png";
        }
    }
}
