using System.Windows;
using AmlaakArab.Business;
using AmlaakArab.Models;

namespace AmlaakArab.UI
{
    public partial class MainWindow : Window
    {
        private PropertyService _propertyService;

        public MainWindow()
        {
            InitializeComponent();
            _propertyService = new PropertyService();
        }

        private void LoadProperties()
        {
            var properties = _propertyService.GetAllProperties();
            // اینجا کد برای نمایش ملک‌ها قرار می‌گیرد
        }

        private void AddNewProperty()
        {
            var property = new Property
            {
                OwnerName = "نام صاحب‌خانه",
                Area = 100,
                Bedrooms = 2,
                SalePrice = 1000000000
            };

            _propertyService.CreateProperty(property);
            LoadProperties();
        }

        private void SearchProperties()
        {
            var results = _propertyService.SearchProperties(
                minPrice: 500000000,
                maxPrice: 2000000000,
                minArea: 80,
                maxArea: 200
            );
            // اینجا کد برای نمایش نتایج جستجو قرار می‌گیرد
        }
    }
}