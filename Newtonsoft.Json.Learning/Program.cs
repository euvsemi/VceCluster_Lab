using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System.Reflection;

namespace Newtonsoft.Json.Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.ContractResolver = new CamelCasePropertyNamesContractResolver();

            JsonConvert.SerializeObject(new Person());

        }
    }


    class Person
    {
        public string Name { get; set; }
        public int Id { get; set; }
    }


    class MyClass :DefaultContractResolver
    {
        protected override string ResolvePropertyName(string propertyName)
        {
            return base.ResolvePropertyName(propertyName);
        }

        protected override JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
        {
            return base.CreatePrimitiveContract(objectType);
        }
    }

    class MyClass2:JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override bool CanConvert(Type objectType)
        {
            throw new NotImplementedException();
        }
    }

    //internal class ConcreteContractResolver : DefaultContractResolver
    //{
    //    protected override JsonContract CreateContract(Type objectType)
    //    {
    //        return base.CreateContract(objectType);
    //    }

    //    protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
    //    {
    //        IList<JsonProperty> properties = base.CreateProperties(type, memberSerialization);
    //        foreach (var item in properties)
    //        {
    //            item.PropertyName = "_" + item.PropertyName;
    //        }
    //        return properties;
    //    }

    //    protected override List<MemberInfo> GetSerializableMembers(Type objectType)
    //    {
    //        List<MemberInfo> members = base.GetSerializableMembers(objectType);
    //        if (objectType.Name == typeof(TestClass).Name)
    //        {
    //            FieldInfo fieldInfo = objectType.GetField("_param", BindingFlags.NonPublic | BindingFlags.Instance);
    //            // 添加私有字段
    //            members.Add(fieldInfo);
    //            // 删除属性
    //            members.RemoveAll(elem => elem.Name == "PropertyRemoved");
    //        }
    //        return members;
    //    }

    //    protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
    //    {
    //        JsonProperty jp = base.CreateProperty(member, memberSerialization);

    //        // 私有属性的Readable必须设置成true才能序列化
    //        if (jp.PropertyName == "_param")
    //        {
    //            jp.Readable = true;
    //        }

    //        // 忽略值为默认值的属性 | TestClass的成员Key的值若是DELETE则不序列化
    //        if (member.DeclaringType == typeof(TestClass))
    //        {
    //            if (member.Name == "Key")
    //            {
    //                // 设置属性的默认值
    //                jp.DefaultValue = "DELETE";
    //                // 忽略值为默认值的属性
    //                jp.DefaultValueHandling = DefaultValueHandling.Ignore;
    //            }
    //        }

    //        // 忽略值为null的属性
    //        jp.NullValueHandling = NullValueHandling.Ignore;
    //        // 忽略值为默认值的属性
    //        jp.DefaultValueHandling = DefaultValueHandling.Ignore;
    //        // 忽略特定名称的属性
    //        if (member.Name == "Id")
    //        {
    //            jp.Ignored = true;
    //        }

    //        // 忽略指定类型的属性
    //        if (jp.PropertyType == typeof(bool))
    //        {
    //            jp.Ignored = true;
    //        }

    //        // 忽略满足指定条件的属性
    //        jp.ShouldSerialize = new Predicate<object>((obj) =>
    //        {
    //            if (member.DeclaringType == typeof(TestClass))
    //            {
    //                TestClass @params = obj as TestClass;
    //                if (@params.Id == 3)
    //                {
    //                    return false;
    //                }
    //                return true;
    //            }
    //            return true;
    //        });

    //        return jp;
    //    }
    //}
}
