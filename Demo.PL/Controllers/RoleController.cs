using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _rolemanager;

        public RoleController(RoleManager<IdentityRole> rolemanager)
        {
            _rolemanager = rolemanager;
        }
    }
}
