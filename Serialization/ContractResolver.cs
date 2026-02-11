using System.Reflection;
using Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace JShared.Serialization;

public class ShouldSerializeContractResolver : DefaultContractResolver
{
    public static readonly ShouldSerializeContractResolver Instance = new ShouldSerializeContractResolver();

    protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization) {
        JsonProperty property = base.CreateProperty(member, memberSerialization);

        if (property.PropertyType == typeof(string))
        {
            property.ShouldSerialize = instance =>
            {
                var str = instance?.GetType().GetProperty(property.UnderlyingName ?? string.Empty)?.GetValue(instance) as string;
                return str.HasValue();
            };
            return property;
        }
        else
        {
            if (property.PropertyType?.GetInterface("IEnumerable") != null)
            {
                property.ShouldSerialize =
                    instance => (instance?.GetType().GetProperty(property.UnderlyingName ?? string.Empty)?.GetValue(instance) as IEnumerable<object>)?.Count() > 0;
                return property;
            }
            else if (property.PropertyType?.GetInterface("IShouldSerialize") != null)
            {
                property.ShouldSerialize =
                    instance => (instance?.GetType().GetProperty(property.UnderlyingName ?? string.Empty)?.GetValue(instance) as IShouldSerialize)?.ShouldSerialize ?? true;
                return property;
            }
        }

        return property;
    }
}

public interface IShouldSerialize
{
    public bool ShouldSerialize { get; }
}