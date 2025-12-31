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
    public class Robot : APINode
    {
        [JsonProperty("bringup_vars")]
        public List<Dictionary<string, string>>? BringupVars { get; set; }

        [JsonProperty("configurations")]
        public List<Dictionary<string, string>>? Configurations { get; set; }

        [JsonProperty("data_center")]
        public string? DataCenter { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("init_pos")]
        public List<Dictionary<string, double>>? InitPos { get; set; }

        [JsonProperty("last_pos")]
        public List<Dictionary<string, double>>? LastPos { get; set; }

        [JsonProperty("meetup_link_hash")]
        public string? MeetupLinkHash { get; set; }

        [JsonProperty("robot_notes")]
        public string? RobotNotes { get; set; }

        [JsonProperty("suite")]
        public string? Suite { get; set; }

        [JsonProperty("target_map_image_uri")]
        public string? TargetMapImageUri { get; set; }

        [JsonProperty("target_os_image_uri")]
        public string? TargetOsImageUri { get; set; }

        [JsonProperty("target_sw_image_uri")]
        public string? TargetSwImageUri { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public Robot()
        {
        }

        public Robot(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
