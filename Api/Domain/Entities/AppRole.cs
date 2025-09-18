using Api.Common.Data;
using Api.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class AppRole : IdentityRole<Guid>, IEntity
{
    public RoleCode Code { get; set; }
}
