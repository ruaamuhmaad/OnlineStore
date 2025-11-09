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
    public partial class Login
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

        private LoginModel loginModel = new();
        private bool isLoading = false;
        private string errorMessage = "";

        private async Task HandleLogin()
        {
            isLoading = true;
            errorMessage = "";

            try
            {
                await Task.Delay(1500);

                if (loginModel.Email == "admin@test.com" && loginModel.Password == "Admin@123")
                {
                    Navigation.NavigateTo("/dashboard");
                }
                else
                {
                    errorMessage = "«·»—Ìœ «·≈·ﬂ —Ê‰Ì √Ê ﬂ·„… «·„—Ê— €Ì— ’ÕÌÕ…";
                }
            }
            catch
            {
                errorMessage = "ÕœÀ Œÿ√ ›Ì «·« ’«·. «·—Ã«¡ «·„Õ«Ê·… „—… √Œ—Ï";
            }
            finally
            {
                isLoading = false;
            }
        }

        public class LoginModel
        {
            public string Email { get; set; } = "";
            public string Password { get; set; } = "";
            public bool RememberMe { get; set; } = false;
        }

        public class LoginModelValidator : AbstractValidator<LoginModel>
        {
            public LoginModelValidator()
            {
                RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("«·»—Ìœ «·≈·ﬂ —Ê‰Ì „ÿ·Ê»")
                    .EmailAddress().WithMessage("«·»—Ìœ «·≈·ﬂ —Ê‰Ì €Ì— ’ÕÌÕ")
                    .MaximumLength(100).WithMessage("«·»—Ìœ «·≈·ﬂ —Ê‰Ì ÿÊÌ· Ãœ«");

                RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("ﬂ·„… «·„—Ê— „ÿ·Ê»…")
                    .MinimumLength(8).WithMessage("ﬂ·„… «·„—Ê— ÌÃ» √‰  ﬂÊ‰ 8 √Õ—› ⁄·Ï «·√ﬁ·")
                    .MaximumLength(50).WithMessage("ﬂ·„… «·„—Ê— ÿÊÌ·… Ãœ«")
                    .Matches(@"[A-Z]").WithMessage("ÌÃ» √‰  Õ ÊÌ ⁄·Ï Õ—› ﬂ»Ì—")
                    .Matches(@"[a-z]").WithMessage("ÌÃ» √‰  Õ ÊÌ ⁄·Ï Õ—› ’€Ì—")
                    .Matches(@"[0-9]").WithMessage("ÌÃ» √‰  Õ ÊÌ ⁄·Ï —ﬁ„")
                    .Matches(@"[@$!%*?&#]").WithMessage("ÌÃ» √‰  Õ ÊÌ ⁄·Ï —„“ Œ«’");
            }
        }
    }
}