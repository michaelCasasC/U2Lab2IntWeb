using Microsoft.AspNetCore.Identity;

namespace SakilaApp.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        // ==================== 1. CREAR ROLES ====================
        string[] roles = { "Administrador", "Supervisor", "Operador", "Consulta" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                Console.WriteLine($" Rol '{role}' creado.");
            }
            else
            {
                Console.WriteLine($"ℹ️ Rol '{role}' ya existe.");
            }
        }

        // ==================== 2. CREAR USUARIOS ====================
        // Datos de usuarios de prueba
        var usuarios = new (string email, string password, string rol)[]
        {
            ("admin@espe.edu.ec", "Admin123*", "Administrador"),
            ("supervisor@espe.edu.ec", "Super123*", "Supervisor"),
            ("operador@espe.edu.ec", "Oper123*", "Operador"),
            ("consulta@espe.edu.ec", "Cons123*", "Consulta")
        };

        foreach (var (email, password, rol) in usuarios)
        {
            // Buscar si el usuario ya existe
            var usuarioExistente = await userManager.FindByEmailAsync(email);

            if (usuarioExistente == null)
            {
                // Crear nuevo usuario
                var nuevoUsuario = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true  // Confirmado automáticamente para pruebas
                };

                var resultado = await userManager.CreateAsync(nuevoUsuario, password);

                if (resultado.Succeeded)
                {
                    Console.WriteLine($"Usuario '{email}' creado.");
                }
                else
                {
                    Console.WriteLine($" Error al crear '{email}': {string.Join(", ", resultado.Errors)}");
                    continue;
                }

                // Obtener el usuario recién creado
                usuarioExistente = await userManager.FindByEmailAsync(email);
            }
            else
            {
                Console.WriteLine($"ℹ️ Usuario '{email}' ya existe.");
            }

            // ==================== 3. ASIGNAR ROL ====================
            if (usuarioExistente != null)
            {
                if (!await userManager.IsInRoleAsync(usuarioExistente, rol))
                {
                    await userManager.AddToRoleAsync(usuarioExistente, rol);
                    Console.WriteLine($"✅ Rol '{rol}' asignado a '{email}'.");
                }
                else
                {
                    Console.WriteLine($"ℹ️ Usuario '{email}' ya tiene el rol '{rol}'.");
                }
            }
        }

        Console.WriteLine(" Seed de Identity completado.");
    }
}