using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace App26
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _httpClient = new HttpClient();
        public ObservableCollection<Vehicle> Vehicles { get; set; } = new ObservableCollection<Vehicle>();
        private List<Vehicle> _allVehicles = new List<Vehicle>();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            LoadVehiclesData();
        }

        private async Task LoadVehiclesData()
        {
            try
            {
                Vehicles.Clear();

                var url = "https://raw.githubusercontent.com/JUANCITOPENA/ARCHIVO_JSON_FOTOS_AUTOS_CLASE/refs/heads/main/vehiculos.json";
                var response = await _httpClient.GetStringAsync(url);

                _allVehicles = JsonConvert.DeserializeObject<List<Vehicle>>(response);

                foreach (var vehicle in _allVehicles)
                {
                    Vehicles.Add(vehicle);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "No se pudo cargar la información: " + ex.Message, "OK");
            }
        }

        // Método para normalizar texto (quitar acentos y convertir a minúsculas)
        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToLower();
        }

        // Método de búsqueda mejorado (incluye modelo)
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = NormalizeText(e.NewTextValue);

            if (string.IsNullOrWhiteSpace(searchText))
            {
                Vehicles.Clear();
                foreach (var vehicle in _allVehicles)
                {
                    Vehicles.Add(vehicle);
                }
                return;
            }

            var filtered = _allVehicles
                .Where(v => NormalizeText(v.Marca).Contains(searchText) ||
                            NormalizeText(v.Tipo).Contains(searchText) ||
                            NormalizeText(v.Modelo).Contains(searchText))
                .ToList();

            Vehicles.Clear();
            foreach (var vehicle in filtered)
            {
                Vehicles.Add(vehicle);
            }
        }

        public class Vehicle
        {
            public string Codigo { get; set; }
            public string Marca { get; set; }
            public string Logo { get; set; }
            public string Tipo { get; set; }
            public string Modelo { get; set; }
            public string Caracteristicas { get; set; }
            public string Imagen { get; set; }
            public int NumeroPuertas { get; set; }
            public string Motor { get; set; }
            public string Combustible { get; set; }
            public string Categoria { get; set; }
            public double Precio_Compra { get; set; }
            public double Precio_Venta { get; set; }
            public int Existencia { get; set; }
        }
    }
}