using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using FluentValidation;

namespace OnlineStore.Components.Pages
{
    public partial class Recharge
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected NavigationManager NavigationManager { get; set; }
        [Inject] protected DialogService DialogService { get; set; }
        [Inject] protected TooltipService TooltipService { get; set; }
        [Inject] protected ContextMenuService ContextMenuService { get; set; }
        [Inject] protected NotificationService NotificationService { get; set; }

        private RechargeModel rechargeModel = new();
        private bool isLoading = false;
        private string successMessage = "";
        private string errorMessage = "";

        private List<string> serviceTypes = new() { "ÊﬂÌ·", " «Ã—", "⁄„Ì·" };
        private List<string> countryCodes = new() { "05", "059", "056" };

        private List<Transaction> recentTransactions = new()
        {
            new Transaction { Id = 1, PhoneNumber = "0599123456", Amount = 50, Date = "06/11/2025", Status = "„ﬂ „·" },
            new Transaction { Id = 2, PhoneNumber = "0567890123", Amount = 25, Date = "06/11/2025", Status = "ﬁÌœ «·„⁄«·Ã…" },
            new Transaction { Id = 3, PhoneNumber = "0591234567", Amount = 100, Date = "06/11/2025", Status = "„ﬂ „·" },
            new Transaction { Id = 4, PhoneNumber = "0568901234", Amount = 75, Date = "06/11/2025", Status = "ﬁÌœ «·„⁄«·Ã…" },
            new Transaction { Id = 5, PhoneNumber = "0599876543", Amount = 150, Date = "06/11/2025", Status = "„ﬂ „·" }
        };

      
        private void SetAmount(decimal amount)
        {
            rechargeModel.Amount = amount;
        }

      
        private async Task HandleRecharge()
        {
            isLoading = true;
            errorMessage = "";
            successMessage = "";

            try
            {
                await Task.Delay(2000);
                successMessage = $" „  ⁄„·Ì… ‘Õ‰ {rechargeModel.Amount} ‘Ìﬂ· »‰Ã«Õ ··—ﬁ„ {rechargeModel.CountryCode}{rechargeModel.PhoneNumber}";
                rechargeModel = new();
            }
            catch
            {
                errorMessage = "ÕœÀ Œÿ√ √À‰«¡ ⁄„·Ì… «·‘Õ‰. «·—Ã«¡ «·„Õ«Ê·… „—… √Œ—Ï.";
            }
            finally
            {
                isLoading = false;
            }
        }

        public class RechargeModel
        {
            public string ServiceType { get; set; } = "ÊﬂÌ·";
            public string Alias { get; set; } = "";
            public string CountryCode { get; set; } = "05";
            public string PhoneNumber { get; set; } = "";
            public decimal Amount { get; set; } = 0;
        }

        public class Transaction
        {
            public int Id { get; set; }
            public string PhoneNumber { get; set; }
            public decimal Amount { get; set; }
            public string Date { get; set; }
            public string Status { get; set; }
        }

        public class RechargeModelValidator : AbstractValidator<RechargeModel>
        {
            public RechargeModelValidator()
            {
                RuleFor(x => x.ServiceType).NotEmpty().WithMessage("‰Ê⁄ «·Œœ„… „ÿ·Ê»");
                RuleFor(x => x.Alias).NotEmpty().WithMessage("«·«”„ «·„” ⁄«— „ÿ·Ê»");
                RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage("—ﬁ„ «·Â« › „ÿ·Ê»")
                    .Matches(@"^\d{7}$").WithMessage("—ﬁ„ «·Â« › ÌÃ» √‰ ÌﬂÊ‰ 7 √—ﬁ«„");
                RuleFor(x => x.Amount)
                    .GreaterThan(0).WithMessage("«·„»·€ ÌÃ» √‰ ÌﬂÊ‰ √ﬂ»— „‰ ’›—");
            }
        }
    }
}
