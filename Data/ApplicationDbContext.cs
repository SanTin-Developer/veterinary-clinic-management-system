using Microsoft.EntityFrameworkCore;

namespace VeterinaryClinicManagementSystem.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
}
