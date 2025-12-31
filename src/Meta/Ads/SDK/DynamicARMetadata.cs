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
    public class DynamicARMetadata : APINode
    {
        [JsonProperty("anchor_point")]
        public List<double>? AnchorPoint { get; set; }

        [JsonProperty("container_effect_enum")]
        public long? ContainerEffectEnum { get; set; }

        [JsonProperty("effect_icon_url")]
        public string? EffectIconUrl { get; set; }

        [JsonProperty("effect_id")]
        public string? EffectId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("platforms")]
        public List<string>? Platforms { get; set; }

        [JsonProperty("scale_factor")]
        public List<double>? ScaleFactor { get; set; }

        [JsonProperty("shadow_texture_url")]
        public string? ShadowTextureUrl { get; set; }

        [JsonProperty("source_url")]
        public string? SourceUrl { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("variant_picker_url")]
        public string? VariantPickerUrl { get; set; }

        public DynamicARMetadata()
        {
        }

        public DynamicARMetadata(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
