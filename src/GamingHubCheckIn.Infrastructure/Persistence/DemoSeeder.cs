using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Persistence;

/// <summary>Vult de database van een bezoeker van de demo met verzonnen gegevens van "vandaag".</summary>
public static class DemoSeeder
{
    public static async Task SeedAsync(AppDbContext db, DateTime now, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);
        await DevelopmentSeeder.AddItemsAsync(db, ct);

        var items = await db.Items.ToDictionaryAsync(i => i.Name, ct);

        var shift = VolunteerShift.Start("Sarah Demo", now.AddMinutes(-150)).Value;
        db.VolunteerShifts.Add(shift);
        await db.SaveChangesAsync(ct);

        // Twee studenten zijn nog binnen, één is al vertrokken
        await VisitAsync("Lotte Voorbeeld", arrived: 95, left: null, ("Headset 03", null), ("Muis 02", null));
        await VisitAsync("Milan Test", arrived: 40, left: null, ("Controller 01", null));
        await VisitAsync("Noor Voorbeeld", arrived: 130, left: 50, ("Headset 01", 52), ("Keyboard 04", 51));

        shift.End(now.AddMinutes(-5));
        await db.SaveChangesAsync(ct);

        async Task VisitAsync(string name, int arrived, int? left, params (string Item, int? Returned)[] loans)
        {
            var arrivedAt = now.AddMinutes(-arrived);
            var student = Student.Register(name, arrivedAt).Value;
            db.Students.Add(student);
            await db.SaveChangesAsync(ct);

            var session = Session.Start(student.Id, arrivedAt);
            db.Sessions.Add(session);
            Log(ActivityAction.StudentRegistered, arrivedAt);
            Log(ActivityAction.CheckedIn, arrivedAt.AddSeconds(1));

            for (var i = 0; i < loans.Length; i++)
            {
                var item = items[loans[i].Item];
                var lentAt = arrivedAt.AddMinutes(1).AddSeconds(i * 5);
                session.LendItem(item, lentAt);
                Log(ActivityAction.ItemLent, lentAt, item);

                if (loans[i].Returned is int returned)
                {
                    var returnedAt = now.AddMinutes(-returned);
                    session.ReturnItem(item.Id, returnedAt);
                    Log(ActivityAction.ItemReturned, returnedAt, item);
                }
            }

            if (left is int minutes)
            {
                session.CheckOut(now.AddMinutes(-minutes));
                Log(ActivityAction.CheckedOut, now.AddMinutes(-minutes));
            }

            await db.SaveChangesAsync(ct);

            void Log(ActivityAction action, DateTime at, Item? item = null) =>
                db.ActivityEntries.Add(ActivityEntry.Record(at, shift.Id, action, student.Id, item?.Id));
        }
    }
}
