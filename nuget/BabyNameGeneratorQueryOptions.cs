using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.BabyNameGenerator
{
    /// <summary>
    /// Query options for the Baby Name Generator API
    /// </summary>
    public class BabyNameGeneratorQueryOptions
    {
        /// <summary>
        /// The gender for the generated names: male, female or unisex. boy, m, girl and f are accepted too
        /// </summary>
        [JsonProperty("gender")]
        public string Gender { get; set; }

        /// <summary>
        /// The number of names to generate
        /// </summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>
        /// Include an AI-generated child face avatar matching gender
        /// </summary>
        [JsonProperty("includeAvatar")]
        public bool? IncludeAvatar { get; set; }
    }
}
