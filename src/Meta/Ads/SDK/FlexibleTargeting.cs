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
    public class FlexibleTargeting : APINode
    {
        [JsonProperty("behaviors")]
        public List<IDName>? Behaviors { get; set; }

        [JsonProperty("college_years")]
        public List<long>? CollegeYears { get; set; }

        [JsonProperty("connections")]
        public List<IDName>? Connections { get; set; }

        [JsonProperty("custom_audiences")]
        public List<IDName>? CustomAudiences { get; set; }

        [JsonProperty("education_majors")]
        public List<IDName>? EducationMajors { get; set; }

        [JsonProperty("education_schools")]
        public List<IDName>? EducationSchools { get; set; }

        [JsonProperty("education_statuses")]
        public List<long>? EducationStatuses { get; set; }

        [JsonProperty("ethnic_affinity")]
        public List<IDName>? EthnicAffinity { get; set; }

        [JsonProperty("family_statuses")]
        public List<IDName>? FamilyStatuses { get; set; }

        [JsonProperty("friends_of_connections")]
        public List<IDName>? FriendsOfConnections { get; set; }

        [JsonProperty("generation")]
        public List<IDName>? Generation { get; set; }

        [JsonProperty("home_ownership")]
        public List<IDName>? HomeOwnership { get; set; }

        [JsonProperty("home_type")]
        public List<IDName>? HomeType { get; set; }

        [JsonProperty("home_value")]
        public List<IDName>? HomeValue { get; set; }

        [JsonProperty("household_composition")]
        public List<IDName>? HouseholdComposition { get; set; }

        [JsonProperty("income")]
        public List<IDName>? Income { get; set; }

        [JsonProperty("industries")]
        public List<IDName>? Industries { get; set; }

        [JsonProperty("interested_in")]
        public List<long>? InterestedIn { get; set; }

        [JsonProperty("interests")]
        public List<IDName>? Interests { get; set; }

        [JsonProperty("life_events")]
        public List<IDName>? LifeEvents { get; set; }

        [JsonProperty("moms")]
        public List<IDName>? Moms { get; set; }

        [JsonProperty("net_worth")]
        public List<IDName>? NetWorth { get; set; }

        [JsonProperty("office_type")]
        public List<IDName>? OfficeType { get; set; }

        [JsonProperty("politics")]
        public List<IDName>? Politics { get; set; }

        [JsonProperty("relationship_statuses")]
        public List<long>? RelationshipStatuses { get; set; }

        [JsonProperty("user_adclusters")]
        public List<IDName>? UserAdclusters { get; set; }

        [JsonProperty("work_employers")]
        public List<IDName>? WorkEmployers { get; set; }

        [JsonProperty("work_positions")]
        public List<IDName>? WorkPositions { get; set; }

        public FlexibleTargeting()
        {
        }

    }
}
