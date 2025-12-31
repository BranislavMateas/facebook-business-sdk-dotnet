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
    public class WhatsAppBusinessPreVerifiedPhoneNumber : APINode
    {
        [JsonProperty("code_verification_status")]
        public CodeVerificationStatus? CodeVerificationStatus { get; set; }

        [JsonProperty("code_verification_time")]
        public string? CodeVerificationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("verification_expiry_time")]
        public string? VerificationExpiryTime { get; set; }

        public WhatsAppBusinessPreVerifiedPhoneNumber()
        {
        }

        public WhatsAppBusinessPreVerifiedPhoneNumber(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class CodeVerificationStatus
        {
            public const string Expired = "EXPIRED";
            public const string NotVerified = "NOT_VERIFIED";
            public const string Verified = "VERIFIED";
        }

        public class CodeMethod
        {
            public const string Sms = "SMS";
            public const string Voice = "VOICE";
        }

    }
}
