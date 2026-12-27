using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Students;

public static class StudentErrors
{
    public static readonly Error NameRequired = new("Student.NameRequired", "Vul de naam van de student in.");
    public static readonly Error NameTooLong = new("Student.NameTooLong", "Deze naam is te lang.");
}
