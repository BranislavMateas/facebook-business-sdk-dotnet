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
    public class CustomConversion : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("aggregation_rule")]
        public string? AggregationRule { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("custom_event_type")]
        public CustomEventType? CustomEventType { get; set; }

        [JsonProperty("data_sources")]
        public List<ExternalEventSource>? DataSources { get; set; }

        [JsonProperty("default_conversion_value")]
        public long? DefaultConversionValue { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("event_source_type")]
        public string? EventSourceType { get; set; }

        [JsonProperty("first_fired_time")]
        public string? FirstFiredTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_archived")]
        public bool? IsArchived { get; set; }

        [JsonProperty("is_unavailable")]
        public bool? IsUnavailable { get; set; }

        [JsonProperty("last_fired_time")]
        public string? LastFiredTime { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offline_conversion_data_set")]
        public OfflineConversionDataSet? OfflineConversionDataSet { get; set; }

        [JsonProperty("pixel")]
        public AdsPixel? Pixel { get; set; }

        [JsonProperty("retention_days")]
        public long? RetentionDays { get; set; }

        [JsonProperty("rule")]
        public string? Rule { get; set; }

        public CustomConversion()
        {
        }

        public CustomConversion(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class CustomEventType
        {
            public const string AddPaymentInfo = "ADD_PAYMENT_INFO";
            public const string AddToCart = "ADD_TO_CART";
            public const string AddToWishlist = "ADD_TO_WISHLIST";
            public const string CompleteRegistration = "COMPLETE_REGISTRATION";
            public const string Contact = "CONTACT";
            public const string ContentView = "CONTENT_VIEW";
            public const string CustomizeProduct = "CUSTOMIZE_PRODUCT";
            public const string Donate = "DONATE";
            public const string FacebookSelected = "FACEBOOK_SELECTED";
            public const string FindLocation = "FIND_LOCATION";
            public const string InitiatedCheckout = "INITIATED_CHECKOUT";
            public const string Lead = "LEAD";
            public const string ListingInteraction = "LISTING_INTERACTION";
            public const string Other = "OTHER";
            public const string Purchase = "PURCHASE";
            public const string Schedule = "SCHEDULE";
            public const string Search = "SEARCH";
            public const string StartTrial = "START_TRIAL";
            public const string SubmitApplication = "SUBMIT_APPLICATION";
            public const string Subscribe = "SUBSCRIBE";
        }

        public class ActionSourceType
        {
            public const string App = "app";
            public const string BusinessMessaging = "business_messaging";
            public const string Chat = "chat";
            public const string Email = "email";
            public const string Other = "other";
            public const string PhoneCall = "phone_call";
            public const string PhysicalStore = "physical_store";
            public const string SystemGenerated = "system_generated";
            public const string Website = "website";
        }

        public async Task<CustomConversion> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "customconversions";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateCustomConversionAsync(fields, parameters);
        }

        public async Task<CustomConversion> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<CustomConversion> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<CustomConversion>();
        }

    }
}
