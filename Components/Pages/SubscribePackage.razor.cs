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
    public partial class SubscribePackage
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

        [Parameter]
        [SupplyParameterFromQuery]
        public string Id { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string Name { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string Price { get; set; }

        string packageName = "";
        string packagePrice = "";
        string subscriptionType = "";
        string userName = "";
        string phonePrefix = "05";
        string phoneNumber = "";
        bool acceptTerms = false;

        List<string> subscriptionTypes = new List<string> { "ÃÊ«·", "Ê« ·", "Œÿ √—÷Ì" };
        List<string> phonePrefixes = new List<string> { "05", "059", "056", "052" };

        protected override void OnInitialized()
        {
            packageName = Name ?? "»«ﬁ… «·≈‰ —‰ ";
            packagePrice = Price ?? "0";
        }

        bool IsFormValid()
        {
            return !string.IsNullOrWhiteSpace(subscriptionType)
                && !string.IsNullOrWhiteSpace(userName)
                && !string.IsNullOrWhiteSpace(phoneNumber)
                && phoneNumber.Length == 7
                && acceptTerms;
        }

        async Task ConfirmSubscription()
        {
            await Task.Delay(2000);
            Navigation.NavigateTo("/internet-packages");
        }

        void Cancel()
        {
            Navigation.NavigateTo("/internet-packages");
        }
    }
}