using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace OnlineStore.Components.Pages
{
    public partial class InternetPackages
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }
        string searchQuery = "";
        List<InternetPackage> internetPackages = new List<InternetPackage>();
        List<InternetPackage> filteredPackages = new List<InternetPackage>();

        public class InternetPackage
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string DataSize { get; set; }
            public string Duration { get; set; }
            public string Speed { get; set; }
            public string Price { get; set; }
            public string OriginalPrice { get; set; }
            public string Icon { get; set; }
            public string Badge { get; set; }
            public bool IsPopular { get; set; }
        }

        protected override void OnInitialized()
        {
            internetPackages = new List<InternetPackage>
        {
            new InternetPackage { Id = 1, Name = "باقة ستارتر", Description = "مثالية للاستخدام اليومي الخفيف", DataSize = "5 جيجا", Duration = "7 أيام", Speed = "4G", Price = "15", Icon = "phone_android", Badge = "", IsPopular = false },
            new InternetPackage { Id = 2, Name = "باقة الأساسية", Description = "للاستخدام المتوسط والتصفح اليومي", DataSize = "10 جيجا", Duration = "14 يوم", Speed = "4G+", Price = "25", Icon = "signal_cellular_alt", Badge = "", IsPopular = true },
            new InternetPackage { Id = 3, Name = "باقة العائلة", Description = "مناسبة للعائلات والاستخدام الكثيف", DataSize = "25 جيجا", Duration = "30 يوم", Speed = "4.5G", Price = "50", OriginalPrice = "65", Icon = "people", Badge = "وفر 15 ₪", IsPopular = true },
            new InternetPackage { Id = 4, Name = "باقة بلس", Description = "للاستخدام المكثف ومشاهدة الفيديوهات", DataSize = "50 جيجا", Duration = "30 يوم", Speed = "5G", Price = "80", OriginalPrice = "100", Icon = "4g_plus_mobiledata", Badge = "وفر 20 ₪", IsPopular = true },
            new InternetPackage { Id = 5, Name = "باقة برو", Description = "غير محدود للاستخدام الاحترافي", DataSize = "100 جيجا", Duration = "30 يوم", Speed = "5G", Price = "120", Icon = "rocket_launch", Badge = "الأفضل", IsPopular = false },
            new InternetPackage { Id = 6, Name = "باقة السفر", Description = "مثالية للمسافرين وقت محدود", DataSize = "15 جيجا", Duration = "10 أيام", Speed = "4G", Price = "30", Icon = "flight", Badge = "", IsPopular = false },
            new InternetPackage { Id = 7, Name = "باقة الطلاب", Description = "خصم خاص للطلاب والشباب", DataSize = "20 جيجا", Duration = "30 يوم", Speed = "4.5G", Price = "35", OriginalPrice = "45", Icon = "school", Badge = "خصم 22%", IsPopular = false },
            new InternetPackage { Id = 8, Name = "باقة الأعمال", Description = "للشركات والاستخدام التجاري", DataSize = "75 جيجا", Duration = "30 يوم", Speed = "5G", Price = "95", Icon = "business_center", Badge = "", IsPopular = false }
        };

            filteredPackages = internetPackages;
        }

        void FilterPackages()
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                filteredPackages = internetPackages;
            }
            else
            {
                filteredPackages = internetPackages
                    .Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)
                             || p.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)
                             || p.DataSize.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        void GoToSubscription(InternetPackage package)
        {
            Navigation.NavigateTo($"/subscribe-package?id={package.Id}&name={package.Name}&price={package.Price}");
        }
    }
}