using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vescariu_Jessica_Lab2.Data;
using Vescariu_Jessica_Lab2.Models;

namespace Vescariu_Jessica_Lab2.Pages.Categories
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BooksCategoriesPageModel
    {
        private readonly Vescariu_Jessica_Lab2.Data.Vescariu_Jessica_Lab2Context _context;

        public CreateModel(Vescariu_Jessica_Lab2.Data.Vescariu_Jessica_Lab2Context context)
        {
            _context = context;
        }
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddAuthorization(options =>
{
         options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));
        });
        // Add services to the container.
        builder.Services.AddRazorPages(options =>
        {
         options.Conventions.AuthorizeFolder("/Books");
         options.Conventions.AllowAnonymousToPage("/Books/Index");
         options.Conventions.AllowAnonymousToPage("/Books/Details");
         options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
        });

        
    }
}
