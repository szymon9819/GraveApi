using Api.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class AppRole : IdentityRole<Guid>
{
    public RoleCode Code { get; set; }
}
