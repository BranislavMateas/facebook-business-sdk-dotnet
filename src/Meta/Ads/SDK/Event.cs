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
    public class Event : APINode
    {
        [JsonProperty("attending_count")]
        public long? AttendingCount { get; set; }

        [JsonProperty("can_guests_invite")]
        public bool? CanGuestsInvite { get; set; }

        [JsonProperty("category")]
        public Category? Category { get; set; }

        [JsonProperty("cover")]
        public CoverPhoto? Cover { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("declined_count")]
        public long? DeclinedCount { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("discount_code_enabled")]
        public bool? DiscountCodeEnabled { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("event_times")]
        public List<ChildEvent>? EventTimes { get; set; }

        [JsonProperty("guest_list_enabled")]
        public bool? GuestListEnabled { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("interested_count")]
        public long? InterestedCount { get; set; }

        [JsonProperty("is_canceled")]
        public bool? IsCanceled { get; set; }

        [JsonProperty("is_draft")]
        public bool? IsDraft { get; set; }

        [JsonProperty("is_online")]
        public bool? IsOnline { get; set; }

        [JsonProperty("is_page_owned")]
        public bool? IsPageOwned { get; set; }

        [JsonProperty("maybe_count")]
        public long? MaybeCount { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("noreply_count")]
        public long? NoreplyCount { get; set; }

        [JsonProperty("online_event_format")]
        public OnlineEventFormat? OnlineEventFormat { get; set; }

        [JsonProperty("online_event_third_party_url")]
        public string? OnlineEventThirdPartyUrl { get; set; }

        [JsonProperty("owner")]
        public Object? Owner { get; set; }

        [JsonProperty("parent_group")]
        public Group? ParentGroup { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("registration_setting")]
        public EventRegistrationSetting? RegistrationSetting { get; set; }

        [JsonProperty("scheduled_publish_time")]
        public string? ScheduledPublishTime { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("ticket_setting")]
        public EventTicketSetting? TicketSetting { get; set; }

        [JsonProperty("ticket_uri")]
        public string? TicketUri { get; set; }

        [JsonProperty("ticket_uri_start_sales_time")]
        public string? TicketUriStartSalesTime { get; set; }

        [JsonProperty("ticketing_privacy_uri")]
        public string? TicketingPrivacyUri { get; set; }

        [JsonProperty("ticketing_terms_uri")]
        public string? TicketingTermsUri { get; set; }

        [JsonProperty("timezone")]
        public string? Timezone { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public Event()
        {
        }

        public Event(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Category
        {
            public const string ClassicLiterature = "CLASSIC_LITERATURE";
            public const string Comedy = "COMEDY";
            public const string Crafts = "CRAFTS";
            public const string Dance = "DANCE";
            public const string Drinks = "DRINKS";
            public const string FitnessAndWorkouts = "FITNESS_AND_WORKOUTS";
            public const string Foods = "FOODS";
            public const string Games = "GAMES";
            public const string Gardening = "GARDENING";
            public const string HealthyLivingAndSelfCare = "HEALTHY_LIVING_AND_SELF_CARE";
            public const string HealthAndMedical = "HEALTH_AND_MEDICAL";
            public const string HomeAndGarden = "HOME_AND_GARDEN";
            public const string MusicAndAudio = "MUSIC_AND_AUDIO";
            public const string Parties = "PARTIES";
            public const string ProfessionalNetworking = "PROFESSIONAL_NETWORKING";
            public const string Religions = "RELIGIONS";
            public const string ShoppingEvent = "SHOPPING_EVENT";
            public const string SocialIssues = "SOCIAL_ISSUES";
            public const string Sports = "SPORTS";
            public const string Theater = "THEATER";
            public const string TvAndMovies = "TV_AND_MOVIES";
            public const string VisualArts = "VISUAL_ARTS";
        }

        public class OnlineEventFormat
        {
            public const string FbLive = "fb_live";
            public const string HorizonEvent = "horizon_event";
            public const string MessengerRoom = "messenger_room";
            public const string None = "none";
            public const string Other = "other";
            public const string ThirdParty = "third_party";
        }

        public class Type
        {
            public const string Community = "community";
            public const string Friends = "friends";
            public const string Group = "group";
            public const string MessengerCommunity = "messenger_community";
            public const string Private = "private";
            public const string Public = "public";
            public const string WorkCompany = "work_company";
        }

        public class EventStateFilter
        {
            public const string Canceled = "canceled";
            public const string Draft = "draft";
            public const string Published = "published";
            public const string ScheduledDraftForPublication = "scheduled_draft_for_publication";
        }

        public class TimeFilter
        {
            public const string Past = "past";
            public const string Upcoming = "upcoming";
        }

    }
}
