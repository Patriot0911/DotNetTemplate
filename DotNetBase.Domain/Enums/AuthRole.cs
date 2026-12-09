using System.ComponentModel;
using System.Runtime.Serialization;

namespace DotNetBase.Domain.Enums
{
    public enum AuthRole
    {
        [Description("User")]
        [EnumMember(Value = "User")]
        User,

        [Description("Admin")]
        [EnumMember(Value = "Admin")]
        Admin
    }
}
