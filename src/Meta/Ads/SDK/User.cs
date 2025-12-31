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
    public class User : APINode
    {
        [JsonProperty("about")]
        public string? About { get; set; }

        [JsonProperty("age_range")]
        public AgeRange? AgeRange { get; set; }

        [JsonProperty("birthday")]
        public string? Birthday { get; set; }

        [JsonProperty("client_business_id")]
        public string? ClientBusinessId { get; set; }

        [JsonProperty("community")]
        public Group? Community { get; set; }

        [JsonProperty("cover")]
        public UserCoverPhoto? Cover { get; set; }

        [JsonProperty("currency")]
        public Currency? Currency { get; set; }

        [JsonProperty("education")]
        public List<EducationExperience>? Education { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("favorite_athletes")]
        public List<Experience>? FavoriteAthletes { get; set; }

        [JsonProperty("favorite_teams")]
        public List<Experience>? FavoriteTeams { get; set; }

        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("hometown")]
        public Page? Hometown { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("inspirational_people")]
        public List<Experience>? InspirationalPeople { get; set; }

        [JsonProperty("install_type")]
        public string? InstallType { get; set; }

        [JsonProperty("installed")]
        public bool? Installed { get; set; }

        [JsonProperty("is_guest_user")]
        public bool? IsGuestUser { get; set; }

        [JsonProperty("is_work_account")]
        public bool? IsWorkAccount { get; set; }

        [JsonProperty("languages")]
        public List<Experience>? Languages { get; set; }

        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("local_news_megaphone_dismiss_status")]
        public bool? LocalNewsMegaphoneDismissStatus { get; set; }

        [JsonProperty("local_news_subscription_status")]
        public bool? LocalNewsSubscriptionStatus { get; set; }

        [JsonProperty("locale")]
        public string? Locale { get; set; }

        [JsonProperty("location")]
        public Page? Location { get; set; }

        [JsonProperty("meeting_for")]
        public List<string>? MeetingFor { get; set; }

        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("name_format")]
        public string? NameFormat { get; set; }

        [JsonProperty("payment_pricepoints")]
        public PaymentPricepoints? PaymentPricepoints { get; set; }

        [JsonProperty("political")]
        public string? Political { get; set; }

        [JsonProperty("profile_pic")]
        public string? ProfilePic { get; set; }

        [JsonProperty("quotes")]
        public string? Quotes { get; set; }

        [JsonProperty("relationship_status")]
        public string? RelationshipStatus { get; set; }

        [JsonProperty("religion")]
        public string? Religion { get; set; }

        [JsonProperty("shared_login_upgrade_required_by")]
        public string? SharedLoginUpgradeRequiredBy { get; set; }

        [JsonProperty("short_name")]
        public string? ShortName { get; set; }

        [JsonProperty("significant_other")]
        public User? SignificantOther { get; set; }

        [JsonProperty("sports")]
        public List<Experience>? Sports { get; set; }

        [JsonProperty("supports_donate_button_in_live_video")]
        public bool? SupportsDonateButtonInLiveVideo { get; set; }

        [JsonProperty("third_party_id")]
        public string? ThirdPartyId { get; set; }

        [JsonProperty("timezone")]
        public double? Timezone { get; set; }

        [JsonProperty("token_for_business")]
        public string? TokenForBusiness { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("verified")]
        public bool? Verified { get; set; }

        [JsonProperty("video_upload_limits")]
        public VideoUploadLimits? VideoUploadLimits { get; set; }

        [JsonProperty("website")]
        public string? Website { get; set; }

        public User()
        {
        }

        public User(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class LocalNewsMegaphoneDismissStatus
        {
            public const string No = "NO";
            public const string Yes = "YES";
        }

        public class LocalNewsSubscriptionStatus
        {
            public const string StatusOff = "STATUS_OFF";
            public const string StatusOn = "STATUS_ON";
        }

        public class Filtering
        {
            public const string Ema = "ema";
            public const string Groups = "groups";
            public const string GroupsSocial = "groups_social";
        }

        public class Type
        {
            public const string ContentUpdate = "content_update";
            public const string Generic = "generic";
        }

    }
}
