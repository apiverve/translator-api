using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.Translator
{
    /// <summary>
    /// Query options for the Translator API
    /// </summary>
    public class TranslatorQueryOptions
    {
        /// <summary>
        /// The text to translate
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// The language code to translate the text to (e.g., fr, es, de); an English language name such as spanish is also accepted
        /// </summary>
        [JsonProperty("target")]
        public string Target { get; set; }

        /// <summary>
        /// The language code of the text to translate (e.g., en), or an English language name. If left blank, language will be auto-detected
        /// </summary>
        [JsonProperty("source")]
        public string Source { get; set; }

        /// <summary>
        /// text (default) or html. With html, tags and attributes are kept and only the text between tags is translated; entities such as &amp; are decoded and may be translated as words. Any other value returns 400
        /// </summary>
        [JsonProperty("format")]
        public string Format { get; set; }
    }
}
