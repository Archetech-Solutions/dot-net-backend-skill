using System.Reflection;

namespace __SOLUTION__.SharedKernel.Extensions;

public static class EnumDescriptionAttribute
{
    public static string GetDescription(this Enum GenericEnum)
    {
        if (GenericEnum == null) return "";

        MemberInfo[] memberInfo = GenericEnum.GetType().GetMember(GenericEnum.ToString());
        if (memberInfo != null && memberInfo.Length > 0)
        {
            var attribs = memberInfo[0].GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false);
            if ((attribs != null && attribs.Length > 0))
            {
                return ((System.ComponentModel.DescriptionAttribute)attribs.ElementAt(0)).Description;
            }
        }
        return GenericEnum.ToString();
    }

}