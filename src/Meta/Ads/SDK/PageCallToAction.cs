/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * This source code is licensed under the license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Meta.Ads.SDK.Interfaces;
using Meta.Ads.SDK.Utilities;

namespace Meta.Ads.SDK
{
    /// <summary>
    /// This class is auto-generated.
    ///
    /// For any issues or feature requests related to this class, please let us know
    /// on github and we'll fix in our codegen framework. We'll not be able to accept
    /// pull request for this class.
    /// </summary>
    public class PageCallToAction : APINode
    {
        [JsonProperty("android_app")]
        public Application? AndroidApp { get; set; }

        [JsonProperty("android_deeplink")]
        public string? AndroidDeeplink { get; set; }

        [JsonProperty("android_destination_type")]
        public string? AndroidDestinationType { get; set; }

        [JsonProperty("android_package_name")]
        public string? AndroidPackageName { get; set; }

        [JsonProperty("android_url")]
        public string? AndroidUrl { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("email_address")]
        public string? EmailAddress { get; set; }

        [JsonProperty("from")]
        public Page? From { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("intl_number_with_plus")]
        public string? IntlNumberWithPlus { get; set; }

        [JsonProperty("iphone_app")]
        public Application? IphoneApp { get; set; }

        [JsonProperty("iphone_deeplink")]
        public string? IphoneDeeplink { get; set; }

        [JsonProperty("iphone_destination_type")]
        public string? IphoneDestinationType { get; set; }

        [JsonProperty("iphone_url")]
        public string? IphoneUrl { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("web_destination_type")]
        public string? WebDestinationType { get; set; }

        [JsonProperty("web_url")]
        public string? WebUrl { get; set; }

        public PageCallToAction()
        {
        }

        public PageCallToAction(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class AndroidDestinationType
        {
            public const string AppDeeplink = "APP_DEEPLINK";
            public const string BecomeAVolunteer = "BECOME_A_VOLUNTEER";
            public const string Email = "EMAIL";
            public const string FacebookApp = "FACEBOOK_APP";
            public const string Follow = "FOLLOW";
            public const string MarketplaceInventoryPage = "MARKETPLACE_INVENTORY_PAGE";
            public const string MenuOnFacebook = "MENU_ON_FACEBOOK";
            public const string Messenger = "MESSENGER";
            public const string MiniShop = "MINI_SHOP";
            public const string MobileCenter = "MOBILE_CENTER";
            public const string None = "NONE";
            public const string PhoneCall = "PHONE_CALL";
            public const string ShopOnFacebook = "SHOP_ON_FACEBOOK";
            public const string Website = "WEBSITE";
        }

        public class IphoneDestinationType
        {
            public const string AppDeeplink = "APP_DEEPLINK";
            public const string BecomeAVolunteer = "BECOME_A_VOLUNTEER";
            public const string Email = "EMAIL";
            public const string FacebookApp = "FACEBOOK_APP";
            public const string Follow = "FOLLOW";
            public const string MarketplaceInventoryPage = "MARKETPLACE_INVENTORY_PAGE";
            public const string MenuOnFacebook = "MENU_ON_FACEBOOK";
            public const string Messenger = "MESSENGER";
            public const string MiniShop = "MINI_SHOP";
            public const string None = "NONE";
            public const string PhoneCall = "PHONE_CALL";
            public const string ShopOnFacebook = "SHOP_ON_FACEBOOK";
            public const string Website = "WEBSITE";
        }

        public class Type
        {
            public const string BecomeAVolunteer = "BECOME_A_VOLUNTEER";
            public const string BookAppointment = "BOOK_APPOINTMENT";
            public const string BookNow = "BOOK_NOW";
            public const string BuyTickets = "BUY_TICKETS";
            public const string CallNow = "CALL_NOW";
            public const string CharityDonate = "CHARITY_DONATE";
            public const string CheckIn = "CHECK_IN";
            public const string ContactUs = "CONTACT_US";
            public const string CreatorStorefront = "CREATOR_STOREFRONT";
            public const string DonateNow = "DONATE_NOW";
            public const string Email = "EMAIL";
            public const string FollowPage = "FOLLOW_PAGE";
            public const string GetDirections = "GET_DIRECTIONS";
            public const string GetOffer = "GET_OFFER";
            public const string GetOfferView = "GET_OFFER_VIEW";
            public const string Interested = "INTERESTED";
            public const string LearnMore = "LEARN_MORE";
            public const string Listen = "LISTEN";
            public const string LocalDevPlatform = "LOCAL_DEV_PLATFORM";
            public const string Message = "MESSAGE";
            public const string MobileCenter = "MOBILE_CENTER";
            public const string OpenApp = "OPEN_APP";
            public const string OrderFood = "ORDER_FOOD";
            public const string PlayMusic = "PLAY_MUSIC";
            public const string PlayNow = "PLAY_NOW";
            public const string PurchaseGiftCards = "PURCHASE_GIFT_CARDS";
            public const string RequestAppointment = "REQUEST_APPOINTMENT";
            public const string RequestQuote = "REQUEST_QUOTE";
            public const string ShopNow = "SHOP_NOW";
            public const string ShopOnFacebook = "SHOP_ON_FACEBOOK";
            public const string SignUp = "SIGN_UP";
            public const string ViewInventory = "VIEW_INVENTORY";
            public const string ViewMenu = "VIEW_MENU";
            public const string ViewShop = "VIEW_SHOP";
            public const string VisitGroup = "VISIT_GROUP";
            public const string WatchNow = "WATCH_NOW";
            public const string WoodhengeSupport = "WOODHENGE_SUPPORT";
        }

        public class WebDestinationType
        {
            public const string BecomeAVolunteer = "BECOME_A_VOLUNTEER";
            public const string BecomeSupporter = "BECOME_SUPPORTER";
            public const string Email = "EMAIL";
            public const string Follow = "FOLLOW";
            public const string Messenger = "MESSENGER";
            public const string MobileCenter = "MOBILE_CENTER";
            public const string None = "NONE";
            public const string ShopOnFacebook = "SHOP_ON_FACEBOOK";
            public const string Website = "WEBSITE";
        }

    }
}
