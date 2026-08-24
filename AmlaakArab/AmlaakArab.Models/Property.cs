using System;

namespace AmlaakArab.Models
{
    public class Property
    {
        public int Id { get; set; }
        
        // شناسایی فایل
        public string FileCode { get; set; }
        public DateTime RegistrationDate { get; set; }
        
        // اطلاعات فنی
        public int Area { get; set; }  // متراژ
        public int Bedrooms { get; set; }
        public int Floor { get; set; }
        public int Units { get; set; }
        public int BuildingAge { get; set; }
        
        // امکانات
        public bool HasParking { get; set; }
        public bool HasStorage { get; set; }
        public bool HasElevator { get; set; }
        
        // جزئیات
        public string Direction { get; set; }  // شمال/جنوب/شرق/غرب
        public string Lighting { get; set; }
        public bool IsRenovated { get; set; }
        public string CabinetType { get; set; }
        public bool HasBalcony { get; set; }
        public string Description { get; set; }
        
        // اطلاعات مالی
        public long SalePrice { get; set; }
        public long Deposit { get; set; }  // رهن
        public long MonthlyRent { get; set; }
        
        // اطلاعات مستاجر
        public string TenantStatus { get; set; }
        public string TenantName { get; set; }
        public string TenantPhone { get; set; }
        public DateTime? EvacuationDate { get; set; }
        
        // اطلاعات صاحب‌خانه
        public string OwnerName { get; set; }
        public string OwnerPhone { get; set; }
        
        // آدرس
        public string FullAddress { get; set; }
        public string BuildingNumber { get; set; }
        public string UnitNumber { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}