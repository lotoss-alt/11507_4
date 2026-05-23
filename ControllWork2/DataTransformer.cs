using System;
using System.Reflection;

namespace ControllWork2
{
    [AttributeUsage(AttributeTargets.Property)]
    public class TrimmedAttribute : Attribute { }

    public class DataTransformer
    {
        private static readonly Type AttrType = typeof(TrimmedAttribute);
        
        public void Transform(object obj)
        {
            if (obj == null)
            {
                return;
            }
            
            var props = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in props)
            {
                if (prop.PropertyType == typeof(string) && prop.IsDefined(AttrType, false))
                {
                    var val = prop.GetValue(obj) as string;
                }
            }
        }
    }
}