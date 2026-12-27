using GamingHubCheckIn.Domain.Students;

namespace GamingHubCheckIn.AppLogic.Abstractions;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(Student student);
}
