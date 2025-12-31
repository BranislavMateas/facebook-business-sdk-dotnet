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
    public class WhatsAppBusinessPartnerClientVerificationSubmission : APINode
    {
        [JsonProperty("client_business_id")]
        public string? ClientBusinessId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("rejection_reasons")]
        public List<RejectionReasons>? RejectionReasons { get; set; }

        [JsonProperty("submitted_info")]
        public Object? SubmittedInfo { get; set; }

        [JsonProperty("submitted_time")]
        public string? SubmittedTime { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        [JsonProperty("verification_status")]
        public VerificationStatus? VerificationStatus { get; set; }

        public WhatsAppBusinessPartnerClientVerificationSubmission()
        {
        }

        public class RejectionReasons
        {
            public const string AddressNotMatching = "ADDRESS_NOT_MATCHING";
            public const string BusinessNotEligible = "BUSINESS_NOT_ELIGIBLE";
            public const string LegalNameNotFoundInDocuments = "LEGAL_NAME_NOT_FOUND_IN_DOCUMENTS";
            public const string LegalNameNotMatching = "LEGAL_NAME_NOT_MATCHING";
            public const string MalformedDocuments = "MALFORMED_DOCUMENTS";
            public const string None = "NONE";
            public const string WebsiteNotMatching = "WEBSITE_NOT_MATCHING";
        }

        public class VerificationStatus
        {
            public const string Approved = "APPROVED";
            public const string Discarded = "DISCARDED";
            public const string Failed = "FAILED";
            public const string Pending = "PENDING";
            public const string Revoked = "REVOKED";
        }

    }
}
