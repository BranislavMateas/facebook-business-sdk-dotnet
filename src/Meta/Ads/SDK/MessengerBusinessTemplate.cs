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
    public class MessengerBusinessTemplate : APINode
    {
        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("components")]
        public List<Object>? Components { get; set; }

        [JsonProperty("creation_time")]
        public long? CreationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("language")]
        public string? Language { get; set; }

        [JsonProperty("language_count")]
        public long? LanguageCount { get; set; }

        [JsonProperty("last_updated_time")]
        public string? LastUpdatedTime { get; set; }

        [JsonProperty("library_template_name")]
        public string? LibraryTemplateName { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("rejected_reason")]
        public string? RejectedReason { get; set; }

        [JsonProperty("rejection_reasons")]
        public Object? RejectionReasons { get; set; }

        [JsonProperty("specific_rejection_reasons")]
        public Object? SpecificRejectionReasons { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public MessengerBusinessTemplate()
        {
        }

        public MessengerBusinessTemplate(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Approved = "APPROVED";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Disabled = "DISABLED";
            public const string InAppeal = "IN_APPEAL";
            public const string LimitExceeded = "LIMIT_EXCEEDED";
            public const string Paused = "PAUSED";
            public const string Pending = "PENDING";
            public const string PendingDeletion = "PENDING_DELETION";
            public const string Rejected = "REJECTED";
        }

    }
}
