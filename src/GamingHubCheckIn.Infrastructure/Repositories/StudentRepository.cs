using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Students;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Repositories;

internal sealed class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public void Add(Student student)
    {
        _context.Students.Add(student);
    }
}
