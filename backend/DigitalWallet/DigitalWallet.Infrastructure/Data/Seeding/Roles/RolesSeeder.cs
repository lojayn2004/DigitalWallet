using DigitalWallet.Application.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Data.Seeding.Roles
{
    internal class RolesSeeder(RoleManager<IdentityRole<Guid>> _roleManager) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct)
        {
            if (!await _roleManager.Roles.AnyAsync(ct))
            {
                var roles = InitialRolesData.Roles;
                foreach (var role in roles)
                {
                    await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }

        }
    }
}
