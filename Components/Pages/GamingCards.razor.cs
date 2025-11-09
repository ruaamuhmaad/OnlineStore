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
    public partial class GamingCards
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
        string selectedCategory = "الكل";
        List<GamingCard> gamingCards = new List<GamingCard>();
        List<GamingCard> filteredCards = new List<GamingCard>();

        public class GamingCard
        {
            public int Id { get; set; }
            public string GameName { get; set; }
            public string Description { get; set; }
            public string Amount { get; set; }
            public string Price { get; set; }
            public string OriginalPrice { get; set; }
            public string Badge { get; set; }
            public string Category { get; set; }
            public bool IsFeatured { get; set; }
            public string LogoUrl { get; set; }
        }

        protected override void OnInitialized()
        {
            gamingCards = new List<GamingCard>
        {
            new GamingCard { Id = 1, GameName = "PUBG Mobile", Description = "60 UC - شحن فوري", LogoUrl = "/images/PUBG Mobile.jpg", Amount = "60 UC", Price = "8", Badge = "", Category = "PUBG", IsFeatured = true },
            new GamingCard { Id = 2, GameName = "PUBG Mobile", Description = "325 UC - شحن فوري", LogoUrl = "/images/PUBG Mobile.jpg", Amount = "325 UC", Price = "35", OriginalPrice = "40", Badge = "وفر 5 ₪", Category = "PUBG", IsFeatured = true },
            new GamingCard { Id = 3, GameName = "PUBG Mobile", Description = "660 UC - شحن فوري", LogoUrl = "/images/PUBG Mobile.jpg", Amount = "660 UC", Price = "70", OriginalPrice = "80", Badge = "الأكثر مبيعاً", Category = "PUBG", IsFeatured = true },
            new GamingCard { Id = 4, GameName = "PUBG Mobile", Description = "1800 UC - شحن فوري", LogoUrl = "/images/PUBG Mobile.jpg", Amount = "1800 UC", Price = "180", OriginalPrice = "200", Badge = "خصم 10%", Category = "PUBG", IsFeatured = false },
            new GamingCard { Id = 5, GameName = "Free Fire", Description = "100 جوهرة - شحن فوري", LogoUrl = "/images/R.jpg", Amount = "100 جوهرة", Price = "10", Badge = "", Category = "FreeFire", IsFeatured = false },
            new GamingCard { Id = 6, GameName = "Free Fire", Description = "310 جوهرة - شحن فوري", LogoUrl = "/images/R.jpg", Amount = "310 جوهرة", Price = "30", Badge = "", Category = "FreeFire", IsFeatured = true },
            new GamingCard { Id = 7, GameName = "Free Fire", Description = "530 جوهرة - شحن فوري", LogoUrl = "/images/R.jpg", Amount = "530 جوهرة", Price = "50", Badge = "", Category = "FreeFire", IsFeatured = false },
            new GamingCard { Id = 8, GameName = "Free Fire", Description = "1080 جوهرة - شحن فوري", LogoUrl = "/images/R.jpg", Amount = "1080 جوهرة", Price = "95", OriginalPrice = "105", Badge = "عرض خاص", Category = "FreeFire", IsFeatured = false },
            new GamingCard { Id = 9, GameName = "PlayStation Store", Description = "بطاقة 25 دولار", LogoUrl = "/images/PlayStationCards.png", Amount = "$25", Price = "90", Badge = "", Category = "PS", IsFeatured = false },
            new GamingCard { Id = 10, GameName = "PlayStation Store", Description = "بطاقة 50 دولار", LogoUrl = "/images/PlayStationCards.png", Amount = "$50", Price = "175", OriginalPrice = "185", Badge = "خصم 10 ₪", Category = "PS", IsFeatured = false },
            new GamingCard { Id = 11, GameName = "PlayStation Store", Description = "بطاقة 100 دولار", LogoUrl = "/images/PlayStationCards.png", Amount = "$100", Price = "340", OriginalPrice = "360", Badge = "وفر 20 ₪", Category = "PS", IsFeatured = false },
            new GamingCard { Id = 12, GameName = "Steam Wallet", Description = "بطاقة 20 دولار", LogoUrl = "/images/Steam-Gift-card.jpg", Amount = "$20", Price = "75", Badge = "", Category = "Steam", IsFeatured = false },
            new GamingCard { Id = 13, GameName = "Steam Wallet", Description = "بطاقة 50 دولار", LogoUrl = "/images/Steam-Gift-card.jpg", Amount = "$50", Price = "180", Badge = "", Category = "Steam", IsFeatured = false },
            new GamingCard { Id = 14, GameName = "Steam Wallet", Description = "بطاقة 100 دولار", LogoUrl = "/images/Steam-Gift-card.jpg", Amount = "$100", Price = "350", OriginalPrice = "370", Badge = "خصم خاص", Category = "Steam", IsFeatured = false }
        };

            filteredCards = gamingCards;
        }

        void SelectCategory(string category)
        {
            selectedCategory = category;
            FilterCards();
        }

        void FilterCards()
        {
            var cards = gamingCards;

            if (selectedCategory != "الكل")
            {
                cards = cards.Where(c => c.Category == selectedCategory).ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                cards = cards.Where(c => c.GameName.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)
                                      || c.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                             .ToList();
            }

            filteredCards = cards;
        }

        void BuyCard(GamingCard card)
        {
            Navigation.NavigateTo($"/buy-gaming-card?id={card.Id}&name={card.GameName}&amount={card.Amount}&price={card.Price}");
        }
    }
}