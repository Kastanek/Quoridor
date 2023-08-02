using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Common
{
    /// <summary>
    /// Newtonsoft.JSON serialization settings for the project.
    /// Sets to serialization to include information about the type of the serialized object when using inheritance.
    /// </summary>
    public class JsonSerialization
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };
    }
}
