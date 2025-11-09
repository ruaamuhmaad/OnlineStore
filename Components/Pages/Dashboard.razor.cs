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
    public partial class Dashboard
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


        public class StatCard { public string Label; public string Value; public string Icon; }
        public class DailyStat { public string Label; public string Value; public string Icon; public string BadgeText; public string BadgeClass; }
        public class QuickService { public string Name; public string Icon; public string Path; }
        public class Activity
        {
            public int Id { get; set; }
            public string Service { get; set; }
            public string Phone { get; set; }
            public double Amount { get; set; }
            public string Date { get; set; }
            public string Status { get; set; }
        }

        List<StatCard> topStats = new List<StatCard>
    {
        new StatCard { Label="عدد الحركات اليوم", Value="20", Icon="event" },
        new StatCard { Label="قيمة الحركات اليوم", Value="2,285", Icon="receipt" },
        new StatCard { Label="حركات استرجاع الرصيد", Value="56", Icon="shopping_cart" },
        new StatCard { Label="رصيد الصومعة", Value="0", Icon="account_balance" },
        new StatCard { Label="رصيد التاجر", Value="0", Icon="account_balance_wallet" },
        new StatCard { Label="رصيد الوكيل", Value="1,800.7", Icon="payments" }
    };

        List<DailyStat> dailyStats = new List<DailyStat>
    {
        new DailyStat { Label="الدخل اليومي", Value="2,450.00 ₪", Icon="trending_up", BadgeText="+18%", BadgeClass="success" },
        new DailyStat { Label="المصروفات", Value="890.50 ₪", Icon="receipt_long", BadgeText="-5%", BadgeClass="warning" },
        new DailyStat { Label="الأرباح الصافية", Value="1,560.00 ₪", Icon="attach_money", BadgeText="+12%", BadgeClass="success" }
    };

        List<Activity> recentActivities = new List<Activity>
    {
        new Activity { Id=1, Service="شحن رصيد", Phone="0591234567", Amount=50, Date="06/11/2025", Status="مكتمل" },
        new Activity { Id=2, Service="حزمة إنترنت", Phone="0599876543", Amount=75, Date="06/11/2025", Status="قيد المعالجة" },
        new Activity { Id=3, Service="بطاقة ألعاب", Phone="0591122334", Amount=100, Date="05/11/2025", Status="ملغاة" },
        new Activity { Id=4, Service="شحن رصيد", Phone="0593344556", Amount=30, Date="06/11/2025", Status="مكتمل" },
        new Activity { Id=5, Service="حزمة إنترنت", Phone="0597788990", Amount=120, Date="06/11/2025", Status="قيد المعالجة" }
    };

        List<QuickService> quickServices = new List<QuickService>
    {
        new QuickService { Name="شحن رصيد", Icon="add_circle", Path="/recharge" },
        new QuickService { Name="حزم الإنترنت", Icon="phone_android", Path="/internet-packages" },
        new QuickService { Name="بطاقات الألعاب", Icon="sports_esports", Path="/gaming-cards" },
        new QuickService { Name="التقارير", Icon="assessment", Path="/reports" },
        new QuickService { Name="تحويل رصيد", Icon="swap_horiz", Path="/transfer-balance" },
        new QuickService { Name="سحب رصيد", Icon="account_balance_wallet", Path="/withdraw-balance" }
    };

        private void NavigateToService(string path)
        {
            Navigation.NavigateTo(path);
        }
    
}
}