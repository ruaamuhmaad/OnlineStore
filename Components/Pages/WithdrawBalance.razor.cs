using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineStore.Components.Pages
{
    public partial class WithdrawBalance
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
        private WithdrawModel withdrawModel = new();
        private bool isLoading = false;
        private string successMessage = "";
        private string errorMessage = "";

        private List<string> withdrawMethods = new() { "ÕÊ«·… »‰ﬂÌ…", "„Õ›Ÿ… ≈·ﬂ —Ê‰Ì…", "ﬂ«‘" };
        private List<string> phonePrefixes = new() { "05", "059", "056", "052" };

        private List<RecentWithdrawal> recentWithdrawals = new()
    {
        new RecentWithdrawal { Amount = 200, Date = "06/11/2025", Status = "„ﬂ „·" },
        new RecentWithdrawal { Amount = 150, Date = "05/11/2025", Status = "ﬁÌœ «·„⁄«·Ã…" },
        new RecentWithdrawal { Amount = 100, Date = "04/11/2025", Status = "„ﬂ „·" }
    };

        private void SetAmount(decimal amount)
        {
            withdrawModel.Amount = amount;
        }

        private async Task HandleWithdraw()
        {
            isLoading = true;
            errorMessage = "";
            successMessage = "";

            try
            {
                await Task.Delay(2000);

                if (withdrawModel.Amount + 10 > 1800.70m)
                {
                    errorMessage = "«·—’Ìœ «·„ Ê›— €Ì— ﬂ«›Ì ·≈ „«„ «·⁄„·Ì… (‘«„· «·—”Ê„)";
                }
                else if (withdrawModel.Amount > 650)
                {
                    errorMessage = " Ã«Ê“  «·Õœ «·„ «Õ ··”Õ» «·ÌÊ„Ì";
                }
                else if (withdrawModel.Amount < 50)
                {
                    errorMessage = "«·Õœ «·√œ‰Ï ··”Õ» ÂÊ 50 ‘Ìﬂ·";
                }
                else
                {
                    successMessage = $" „ ≈—”«· ÿ·» ”Õ» {withdrawModel.Amount} ‘Ìﬂ· »‰Ã«Õ. ”Ì „ «·„⁄«·Ã… Œ·«· 24 ”«⁄….";
                    withdrawModel = new();
                }
            }
            catch
            {
                errorMessage = "ÕœÀ Œÿ√ √À‰«¡ ⁄„·Ì… «·”Õ». «·—Ã«¡ «·„Õ«Ê·… „—… √Œ—Ï.";
            }
            finally
            {
                isLoading = false;
            }
        }

        public class WithdrawModel
        {
            public string Method { get; set; } = "";
            public decimal Amount { get; set; } = 0;
            public string AccountNumber { get; set; } = "";
            public string PhonePrefix { get; set; } = "05";
            public string PhoneNumber { get; set; } = "";
            public string Notes { get; set; } = "";
        }

        public class RecentWithdrawal
        {
            public decimal Amount { get; set; }
            public string Date { get; set; }
            public string Status { get; set; }
        }

        public class WithdrawModelValidator : AbstractValidator<WithdrawModel>
        {
            public WithdrawModelValidator()
            {
                RuleFor(x => x.Method).NotEmpty().WithMessage("ÿ—Ìﬁ… «·”Õ» „ÿ·Ê»…");
                RuleFor(x => x.Amount)
                    .GreaterThanOrEqualTo(50).WithMessage("«·Õœ «·√œ‰Ï ··”Õ» 50 ‘Ìﬂ·")
                    .LessThanOrEqualTo(1000).WithMessage("«·Õœ «·√ﬁ’Ï ··”Õ» 1000 ‘Ìﬂ·");
                RuleFor(x => x.AccountNumber).NotEmpty().WithMessage("—ﬁ„ «·Õ”«» „ÿ·Ê»");
                RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage("—ﬁ„ «·Â« › „ÿ·Ê»")
                    .Matches(@"^\d{7}$").WithMessage("—ﬁ„ «·Â« › ÌÃ» √‰ ÌﬂÊ‰ 7 √—ﬁ«„");
            }
        }
    }
}