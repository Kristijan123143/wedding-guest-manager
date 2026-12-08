using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1
{
    public class Program
    {
		public static async Task Main(string[] args)
		{
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));


			builder.Services
	                .AddDefaultIdentity<IdentityUser>(options =>
	                    {
		                    options.SignIn.RequireConfirmedAccount = false;
	                    })
	                .AddRoles<IdentityRole>()
	                .AddEntityFrameworkStores<ApplicationDbContext>();

			builder.Services.AddRazorPages();

			// Return JSON with status 401 or 403 for API requests.
			// MVC pages continue to redirect to Login or Access Denied.
			builder.Services.ConfigureApplicationCookie(options =>
			{
				options.Events.OnRedirectToLogin = context =>
				{
					if (context.Request.Path.StartsWithSegments("/api"))
					{
						context.Response.StatusCode = StatusCodes.Status401Unauthorized;

						return context.Response.WriteAsJsonAsync(new
						{
							message = "You must be logged in to access this resource."
						});
					}

					context.Response.Redirect(context.RedirectUri);
					return Task.CompletedTask;
				};

				options.Events.OnRedirectToAccessDenied = context =>
				{
					if (context.Request.Path.StartsWithSegments("/api"))
					{
						context.Response.StatusCode = StatusCodes.Status403Forbidden;

						return context.Response.WriteAsJsonAsync(new
						{
							message = "You do not have permission to access this resource."
						});
					}

					context.Response.Redirect(context.RedirectUri);
					return Task.CompletedTask;
				};
			});

			var app = builder.Build();

			using (var scope = app.Services.CreateScope())
			{
				var roleManager = scope.ServiceProvider
					.GetRequiredService<RoleManager<IdentityRole>>();

				// Ensure the required roles exist before the application handles requests.
				// Existing roles are reused to avoid duplicates.
				string[] roleNames = { "Admin", "User" };

				foreach (var roleName in roleNames)
				{
					if (!await roleManager.RoleExistsAsync(roleName))
					{
						var result = await roleManager.CreateAsync(
							new IdentityRole(roleName));

						if (!result.Succeeded)
						{
							var errors = string.Join(", ",
								result.Errors.Select(error => error.Description));

							throw new InvalidOperationException(
								$"Could not create role '{roleName}': {errors}");
						}
					}
				}

				if (app.Environment.IsDevelopment())
				{
					var adminEmail = builder.Configuration["AdminAccount:Email"];

					if (!string.IsNullOrWhiteSpace(adminEmail))
					{
						var userManager = scope.ServiceProvider
							.GetRequiredService<UserManager<IdentityUser>>();

						var adminUser = await userManager.FindByEmailAsync(adminEmail);

						if (adminUser == null)
						{
							throw new InvalidOperationException(
								"Admin account was not found. Check AdminAccount:Email.");
						}

						if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
						{
							var result = await userManager.AddToRoleAsync(
								adminUser, "Admin");

							if (!result.Succeeded)
							{
								var errors = string.Join(", ",
									result.Errors.Select(error => error.Description));

								throw new InvalidOperationException(
									$"Could not assign Admin role: {errors}");
							}
						}
					}
				}
			}

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting(); 

			app.UseAuthentication();
			app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

			app.MapRazorPages();

			await app.RunAsync();
        }
    }
}
