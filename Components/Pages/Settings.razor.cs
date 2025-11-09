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
    public partial class Settings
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

        private bool notificationsEnabled = true;
        private bool emailNotifications = true;
        private bool twoFactorAuth = false;
        private string selectedLanguage = "«·⁄—»Ì…";

        private List<string> languages = new() { "«·⁄—»Ì…", "English" };

        private List<ActiveSession> activeSessions = new()
    {
        new ActiveSession { Device = "Windows PC", Icon = "computer", Location = "Ã»«⁄° ›·”ÿÌ‰", Time = "«·¬‰", IsCurrent = true },
        new ActiveSession { Device = "Android Phone", Icon = "smartphone", Location = "—«„ «··Â° ›·”ÿÌ‰", Time = "„‰– ”«⁄ Ì‰", IsCurrent = false },
        new ActiveSession { Device = "iPad", Icon = "tablet", Location = "‰«»·”° ›·”ÿÌ‰", Time = "√„”", IsCurrent = false }
    };

        private async Task HandleLogout()
        {
            await Task.Delay(500);
            Navigation.NavigateTo("/", true);
        }

        public class ActiveSession
        {
            public string Device { get; set; }
            public string Icon { get; set; }
            public string Location { get; set; }
            public string Time { get; set; }
            public bool IsCurrent { get; set; }
        }
    }
}