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
    public partial class BuyGaming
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

        [Parameter, SupplyParameterFromQuery] public string Id { get; set; }
        [Parameter, SupplyParameterFromQuery] public string Name { get; set; }
        [Parameter, SupplyParameterFromQuery] public string Amount { get; set; }
        [Parameter, SupplyParameterFromQuery] public string Price { get; set; }

        string cardName = "", cardAmount = "", cardPrice = "";
        string accountType = "", playerId = "", phonePrefix = "05", phoneNumber = "", email = "", notes = "";
        string paymentMethod = "wallet";
        bool acceptTerms = false;

        List<string> accountTypes = new() { "Õ”«» ‘Œ’Ì", "Õ”«» «Õ —«›Ì", "Õ”«»  Ã—Ì»Ì" };
        List<string> phonePrefixes = new() { "05", "059", "056", "052" };

        protected override void OnInitialized()
        {
            cardName = Name ?? "»ÿ«ﬁ… √·⁄«»";
            cardAmount = Amount ?? "";
            cardPrice = Price ?? "0";
        }

        bool IsFormValid() =>
            !string.IsNullOrWhiteSpace(accountType)
            && !string.IsNullOrWhiteSpace(playerId)
            && !string.IsNullOrWhiteSpace(phoneNumber)
            && phoneNumber.Length == 7
            && acceptTerms;

        async Task ConfirmPurchase()
        {
            await Task.Delay(2500);
            Navigation.NavigateTo("/gaming-cards");
        }

        void Cancel() => Navigation.NavigateTo("/gaming-cards");
    
}
}