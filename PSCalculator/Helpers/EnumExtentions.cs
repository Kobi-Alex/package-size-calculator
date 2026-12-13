using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace PSCalculator.Helpers
{
    internal static class EnumExtentions
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());

            if (field == null)
            {
                throw new ArgumentException("Field not found for enum value.", nameof(value));
            }

            var attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;

            return attr == null ? value.ToString() : attr.Description;
        }
    }
}
