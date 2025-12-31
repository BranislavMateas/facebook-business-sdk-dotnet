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
    public class ConversionActionQuery : APINode
    {
        [JsonProperty("action.type")]
        public List<Object>? ActionType { get; set; }

        [JsonProperty("application")]
        public List<Object>? Application { get; set; }

        [JsonProperty("conversion_id")]
        public List<string>? ConversionId { get; set; }

        [JsonProperty("creative")]
        public List<Object>? Creative { get; set; }

        [JsonProperty("dataset")]
        public List<string>? Dataset { get; set; }

        [JsonProperty("event")]
        public List<string>? Event { get; set; }

        [JsonProperty("event.creator")]
        public List<string>? EventCreator { get; set; }

        [JsonProperty("event_type")]
        public List<string>? EventType { get; set; }

        [JsonProperty("fb_pixel")]
        public List<string>? FbPixel { get; set; }

        [JsonProperty("fb_pixel_event")]
        public List<string>? FbPixelEvent { get; set; }

        [JsonProperty("leadgen")]
        public List<string>? Leadgen { get; set; }

        [JsonProperty("object")]
        public List<string>? Object { get; set; }

        [JsonProperty("object.domain")]
        public List<string>? ObjectDomain { get; set; }

        [JsonProperty("offer")]
        public List<string>? Offer { get; set; }

        [JsonProperty("offer.creator")]
        public List<string>? OfferCreator { get; set; }

        [JsonProperty("offsite_pixel")]
        public List<string>? OffsitePixel { get; set; }

        [JsonProperty("page")]
        public List<string>? Page { get; set; }

        [JsonProperty("page.parent")]
        public List<string>? PageParent { get; set; }

        [JsonProperty("post")]
        public List<string>? Post { get; set; }

        [JsonProperty("post.object")]
        public List<string>? PostObject { get; set; }

        [JsonProperty("post.object.wall")]
        public List<string>? PostObjectWall { get; set; }

        [JsonProperty("post.wall")]
        public List<string>? PostWall { get; set; }

        [JsonProperty("question")]
        public List<string>? Question { get; set; }

        [JsonProperty("question.creator")]
        public List<string>? QuestionCreator { get; set; }

        [JsonProperty("response")]
        public List<string>? Response { get; set; }

        [JsonProperty("subtype")]
        public List<string>? Subtype { get; set; }

        public ConversionActionQuery()
        {
        }

    }
}
