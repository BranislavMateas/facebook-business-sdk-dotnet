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
    public class IGUpcomingEvent : APINode
    {
        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("notification_subtypes")]
        public List<string>? NotificationSubtypes { get; set; }

        [JsonProperty("notification_target_time")]
        public string? NotificationTargetTime { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        public IGUpcomingEvent()
        {
        }

        public IGUpcomingEvent(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class NotificationSubtypes
        {
            public const string AfterEvent1day = "AFTER_EVENT_1DAY";
            public const string AfterEvent2day = "AFTER_EVENT_2DAY";
            public const string AfterEvent3day = "AFTER_EVENT_3DAY";
            public const string AfterEvent4day = "AFTER_EVENT_4DAY";
            public const string AfterEvent5day = "AFTER_EVENT_5DAY";
            public const string AfterEvent6day = "AFTER_EVENT_6DAY";
            public const string AfterEvent7day = "AFTER_EVENT_7DAY";
            public const string BeforeEvent15min = "BEFORE_EVENT_15MIN";
            public const string BeforeEvent1day = "BEFORE_EVENT_1DAY";
            public const string BeforeEvent1hour = "BEFORE_EVENT_1HOUR";
            public const string BeforeEvent2day = "BEFORE_EVENT_2DAY";
            public const string EventStart = "EVENT_START";
            public const string Rescheduled = "RESCHEDULED";
        }

        public class NotificationTargetTime
        {
            public const string EventEnd = "EVENT_END";
            public const string EventStart = "EVENT_START";
        }

    }
}
