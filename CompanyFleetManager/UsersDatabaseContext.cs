using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyFleetManager
{
    public class UsersDatabaseContext : IdentityDbContext<IdentityUser>
    {
        public UsersDatabaseContext(DbContextOptions<UsersDatabaseContext> options) : base(options) { }
    }
}
