using Deli.Entities;
using Deli.Interface;
using Deli.Repository;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA;

public class RoleSeeder
{
    private readonly DataContext _context;

    public RoleSeeder(DataContext context)
    {
        _context = context;
    }


    public void AddRole()
    {
        var role = _context.Roles
            .Include(role1 => role1.RolePermissions)
            .ThenInclude(permission => permission.Permission)
            .FirstOrDefault(x => x.Name == "Super Admin");
        var per = _context.Permissions.ToList();


        if (role==null)
        {
            Role newRole = new Role()
            {
                Name = "Super Admin",
                RolePermissions = new List<RolePermission>()
            };

            newRole = _context.Roles.Add(newRole).Entity;
            foreach (var permissions in per)
            {
                newRole.RolePermissions.Add(new RolePermission()
                {
                    Permission = permissions,
                    Role = newRole,
                    RoleId = newRole.Id,
                    Id = Guid.NewGuid()
                });
            }


            _context.Users.Add(new AppUser()
            {
                RoleId = newRole.Id,
                Email = "admin@example.com",
                IsLocked = false,
                UserType = UserType.ADMIN,
                OTPrequired = false,
                Password = BCrypt.Net.BCrypt.HashPassword("12345678"),
                FullName = "Super Admin"
            });
            _context.SaveChanges();
            }
        var user = _context.Roles.FirstOrDefault(u => u.Name == "User");
        if (user == null)
        {
            Role userRole = new Role()
            {
                Name = "User",
                RolePermissions = new List<RolePermission>()

            };
            userRole = _context.Roles.Add(userRole).Entity;

            _context.SaveChanges();
        }
        var delivery = _context.Roles.FirstOrDefault(u => u.Name == "Delivery");
        if (delivery == null)
        {
            Role deliveryRole = new Role()
            {
                Name = "Delivery",
                RolePermissions = new List<RolePermission>()

            };
            deliveryRole = _context.Roles.Add(deliveryRole).Entity;

            _context.SaveChanges();
        }
        var dummyrole = _context.Roles.FirstOrDefault(u => u.Name == "Dummy");
        if (dummyrole == null)
        {
            Role dummyRole = new Role()
            {
                Name = "Dummy",

            };
            dummyRole = _context.Roles.Add(dummyRole).Entity;

            _context.SaveChanges();
        }
    }
}