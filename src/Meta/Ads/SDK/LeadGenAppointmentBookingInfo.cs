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
    public class LeadGenAppointmentBookingInfo : APINode
    {
        [JsonProperty("advertiser_timezone_offset")]
        public string? AdvertiserTimezoneOffset { get; set; }

        [JsonProperty("appointment_durations")]
        public List<string>? AppointmentDurations { get; set; }

        [JsonProperty("appointment_slots_by_day")]
        public List<LeadGenAppointmentSlotsByDay>? AppointmentSlotsByDay { get; set; }

        public LeadGenAppointmentBookingInfo()
        {
        }

    }
}
