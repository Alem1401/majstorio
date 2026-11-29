using Majstorio.Model.Results;
using Majstorio.Services.Database;
using Majstorio.Services.Enums;
using Microsoft.EntityFrameworkCore;

namespace Majstorio.Services.RequestStateMachine;

public static class StatusTransitions
{
    private static readonly Dictionary<RequestStatus, RequestStatus[]> RequestMoves = new()
    {
        [RequestStatus.Created] = [RequestStatus.OfferAccepted, RequestStatus.Cancelled],
        [RequestStatus.OfferAccepted] = [RequestStatus.AppointmentConfirmed, RequestStatus.Cancelled],
        [RequestStatus.AppointmentConfirmed] = [RequestStatus.Completed, RequestStatus.Cancelled],
        [RequestStatus.Completed] = [],
        [RequestStatus.Cancelled] = []
    };

    private static readonly Dictionary<AppointmentStatus, AppointmentStatus[]> AppointmentMoves = new()
    {
        [AppointmentStatus.Pending] = [AppointmentStatus.Confirmed, AppointmentStatus.Cancelled],
        [AppointmentStatus.Confirmed] = [AppointmentStatus.Completed, AppointmentStatus.Cancelled],
        [AppointmentStatus.Completed] = [],
        [AppointmentStatus.Cancelled] = []
    };

    public static bool IsAllowed(RequestStatus from, RequestStatus to) => RequestMoves[from].Contains(to);

    public static bool IsAllowed(AppointmentStatus? from, AppointmentStatus to) =>
        from == null ? to == AppointmentStatus.Pending : AppointmentMoves[from.Value].Contains(to);

    public static async Task LockRequestAsync(MajstorioDbContext ctx, int serviceRequestId)
    {
        if (ctx.Database.IsSqlServer())
            await ctx.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT Id FROM ServiceRequests WITH (UPDLOCK, ROWLOCK) WHERE Id = {serviceRequestId}");
    }

    public static void RecordCreated(MajstorioDbContext ctx, ServiceRequest request, int userId, DateTime atUtc)
    {
        request.Status = RequestStatus.Created;
        ctx.StatusHistories.Add(new StatusHistory
        {
            ServiceRequest = request, ChangedByUserId = userId, ChangedAtUtc = atUtc,
            PreviousStatus = null, NewStatus = RequestStatus.Created
        });
    }

    public static Result Move(
        MajstorioDbContext ctx, ServiceRequest request, RequestStatus newStatus, int userId, DateTime atUtc,
        Appointment? appointment = null, AppointmentStatus? newAppointmentStatus = null, string? note = null)
    {
        if (!IsAllowed(request.Status, newStatus))
            return Result.Failure(ErrorType.Conflict, $"A request cannot move from {request.Status} to {newStatus}.");

        var history = new StatusHistory
        {
            ServiceRequest = request, ChangedByUserId = userId, ChangedAtUtc = atUtc,
            PreviousStatus = request.Status, NewStatus = newStatus, Note = note
        };

        if (appointment != null && newAppointmentStatus.HasValue)
        {
            var isNew = ctx.Entry(appointment).State == EntityState.Detached;
            AppointmentStatus? previous = isNew ? null : appointment.Status;
            if (!IsAllowed(previous, newAppointmentStatus.Value))
                return Result.Failure(ErrorType.Conflict,
                    $"An appointment cannot move from {previous?.ToString() ?? "new"} to {newAppointmentStatus}.");

            appointment.Status = newAppointmentStatus.Value;
            history.Appointment = appointment;
            history.PreviousAppointmentStatus = previous;
            history.NewAppointmentStatus = newAppointmentStatus;
        }

        request.Status = newStatus;
        ctx.StatusHistories.Add(history);
        return Result.Success();
    }
}
