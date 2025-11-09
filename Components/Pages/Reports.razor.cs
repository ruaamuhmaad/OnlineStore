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
    public partial class Reports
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

        string selectedPeriod = "Â–« «·‘Â—";
        string selectedChartPeriod = "¬Œ— 6 √‘Â—";

        string[] periods = { "Â–« «·‘Â—", "«·‘Â— «·„«÷Ì", "¬Œ— 3 √‘Â—", "Â–« «·⁄«„" };
        string[] chartPeriods = { "¬Œ— 6 √‘Â—", "¬Œ— ”‰…" };

        public class ChartData
        {
            public string Month { get; set; }
            public decimal Income { get; set; }
            public decimal Expense { get; set; }
        }

        List<ChartData> chartData = new List<ChartData>
    {
        new ChartData { Month = "Ì‰«Ì—", Income = 2800, Expense = 1200 },
        new ChartData { Month = "›»—«Ì—", Income = 2400, Expense = 1500 },
        new ChartData { Month = "„«—”", Income = 2600, Expense = 1100 },
        new ChartData { Month = "√»—Ì·", Income = 2200, Expense = 1800 },
        new ChartData { Month = "„«ÌÊ", Income = 2900, Expense = 1400 },
        new ChartData { Month = "ÌÊ‰ÌÊ", Income = 2500, Expense = 1600 }
    };

        public class Category
        {
            public string Name { get; set; }
            public string Icon { get; set; }
            public decimal Amount { get; set; }
            public int Percentage { get; set; }
            public string Color { get; set; }
        }

        List<Category> categories = new List<Category>
    {
        new Category { Name = "‘Õ‰ —’Ìœ", Icon = "add_circle", Amount = 3500, Percentage = 45, Color = "#324755" },
        new Category { Name = "Õ“„ ≈‰ —‰ ", Icon = "phone_android", Amount = 2800, Percentage = 35, Color = "#87BCBF" },
        new Category { Name = "»ÿ«ﬁ«  √·⁄«»", Icon = "sports_esports", Amount = 1200, Percentage = 15, Color = "#D97D54" },
        new Category { Name = "√Œ—Ï", Icon = "more_horiz", Amount = 500, Percentage = 5, Color = "#B9B0A2" }
    };

        public class Transaction
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public string Icon { get; set; }
            public string IconBg { get; set; }
            public string Date { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
        }

        List<Transaction> transactions = new List<Transaction>
    {
        new Transaction { Name="‘Õ‰ —’Ìœ - ⁄„Ì·", Category="≈Ì—«œ", Icon="add_circle", IconBg="#324755", Date="6 ‰Ê›„»— 2025", Amount=200, Status="„ﬂ „·" },
        new Transaction { Name="Õ“„… ≈‰ —‰ ", Category="≈Ì—«œ", Icon="phone_android", IconBg="#87BCBF", Date="6 ‰Ê›„»— 2025", Amount=150, Status="„ﬂ „·" },
        new Transaction { Name="”Õ» —’Ìœ", Category="„’—Ê›", Icon="remove_circle", IconBg="#D97D54", Date="5 ‰Ê›„»— 2025", Amount=-500, Status="„⁄·ﬁ" },
        new Transaction { Name="»ÿ«ﬁ… √·⁄«»", Category="≈Ì—«œ", Icon="sports_esports", IconBg="#324755", Date="5 ‰Ê›„»— 2025", Amount=100, Status="„ﬂ „·" },
        new Transaction { Name=" ÕÊÌ· —’Ìœ", Category="„’—Ê›", Icon="swap_horiz", IconBg="#D97D54", Date="4 ‰Ê›„»— 2025", Amount=-300, Status="„ﬂ „·" }
    };
    
}
}