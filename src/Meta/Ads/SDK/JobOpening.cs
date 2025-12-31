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
    public class JobOpening : APINode
    {
        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("application_callback_url")]
        public string? ApplicationCallbackUrl { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("errors")]
        public List<string>? Errors { get; set; }

        [JsonProperty("external_company_facebook_url")]
        public string? ExternalCompanyFacebookUrl { get; set; }

        [JsonProperty("external_company_full_address")]
        public string? ExternalCompanyFullAddress { get; set; }

        [JsonProperty("external_company_id")]
        public string? ExternalCompanyId { get; set; }

        [JsonProperty("external_company_name")]
        public string? ExternalCompanyName { get; set; }

        [JsonProperty("external_id")]
        public string? ExternalId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("job_status")]
        public JobStatus? JobStatus { get; set; }

        [JsonProperty("latitude")]
        public double? Latitude { get; set; }

        [JsonProperty("longitude")]
        public double? Longitude { get; set; }

        [JsonProperty("offsite_application_url")]
        public string? OffsiteApplicationUrl { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("photo")]
        public Photo? Photo { get; set; }

        [JsonProperty("platform_review_status")]
        public PlatformReviewStatus? PlatformReviewStatus { get; set; }

        [JsonProperty("post")]
        public Post? Post { get; set; }

        [JsonProperty("remote_type")]
        public string? RemoteType { get; set; }

        [JsonProperty("review_rejection_reasons")]
        public List<ReviewRejectionReasons>? ReviewRejectionReasons { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        public JobOpening()
        {
        }

        public JobOpening(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class JobStatus
        {
            public const string Closed = "CLOSED";
            public const string Draft = "DRAFT";
            public const string Open = "OPEN";
            public const string Provisional = "PROVISIONAL";
        }

        public class PlatformReviewStatus
        {
            public const string Approved = "APPROVED";
            public const string Pending = "PENDING";
            public const string Rejected = "REJECTED";
        }

        public class ReviewRejectionReasons
        {
            public const string AdultContent = "ADULT_CONTENT";
            public const string Discrimination = "DISCRIMINATION";
            public const string Drugs = "DRUGS";
            public const string GenericDefault = "GENERIC_DEFAULT";
            public const string Illegal = "ILLEGAL";
            public const string Impersonation = "IMPERSONATION";
            public const string Misleading = "MISLEADING";
            public const string MultilevelMarketing = "MULTILEVEL_MARKETING";
            public const string PersonalInfo = "PERSONAL_INFO";
            public const string Sexual = "SEXUAL";
        }

        public class Type
        {
            public const string Contract = "CONTRACT";
            public const string FullTime = "FULL_TIME";
            public const string Internship = "INTERNSHIP";
            public const string PartTime = "PART_TIME";
            public const string Volunteer = "VOLUNTEER";
        }

    }
}
