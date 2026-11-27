using System;
using System.Collections.Generic;

namespace FE55332Api.Data.Entities;

public partial class UserInfo
{
    public string UserName { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;
}
