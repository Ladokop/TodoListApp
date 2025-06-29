using Microsoft.Extensions.Logging;

namespace TodoListApp.Services.Implementations.Logging;
internal static class WebApiServiceLogging
{
    private static readonly Action<ILogger, Exception?> RequestingAllValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1, nameof(RequestingAll)),
            "Requesting all to-do lists from Web API.");

    private static readonly Action<ILogger, int, Exception?> ReceivedCountValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(2, nameof(ReceivedCount)),
            "Received {Count} to-do lists from Web API.");

    private static readonly Action<ILogger, int, Exception?> RequestingByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(3, nameof(RequestingById)),
            "Requesting to-do list with ID {Id} from Web API.");

    private static readonly Action<ILogger, int, Exception?> ReceivedByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(4, nameof(ReceivedById)),
            "Received to-do list with ID {Id} from Web API.");

    private static readonly Action<ILogger, int, Exception?> NotFoundValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(5, nameof(NotFound)),
            "To-do list with ID {Id} not found in Web API.");

    private static readonly Action<ILogger, Exception?> HttpErrorGettingAllValue =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(6, nameof(HttpErrorGettingAll)),
            "HTTP error occurred while getting all to-do lists.");

    private static readonly Action<ILogger, Exception?> GeneralErrorGettingAllValue =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(7, nameof(GeneralErrorGettingAll)),
            "General error occurred while getting all to-do lists.");

    private static readonly Action<ILogger, int, Exception?> HttpErrorGettingByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(8, nameof(HttpErrorGettingById)),
            "HTTP error occurred while getting to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> GeneralErrorGettingByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(9, nameof(GeneralErrorGettingById)),
            "General error occurred while getting to-do list with ID {Id}.");

    private static readonly Action<ILogger, string, Exception?> AddingValue =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(10, nameof(Adding)),
            "Adding new to-do list via Web API with title '{Title}'.");

    private static readonly Action<ILogger, int, Exception?> AddedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(11, nameof(Added)),
            "Added to-do list via Web API with ID {Id}.");

    private static readonly Action<ILogger, Exception?> HttpErrorAddingValue =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(12, nameof(HttpErrorAdding)),
            "HTTP error occurred while adding a new to-do list.");

    private static readonly Action<ILogger, Exception?> GeneralErrorAddingValue =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(13, nameof(GeneralErrorAdding)),
            "General error occurred while adding a new to-do list.");

    private static readonly Action<ILogger, int, Exception?> DeletingValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(14, nameof(Deleting)),
            "Deleting to-do list with ID {Id} via Web API.");

    private static readonly Action<ILogger, int, Exception?> DeletedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(15, nameof(Deleted)),
            "Deleted to-do list with ID {Id} via Web API.");

    private static readonly Action<ILogger, int, string, Exception?> DeleteFailedValue =
        LoggerMessage.Define<int, string>(
            LogLevel.Warning,
            new EventId(16, nameof(DeleteFailed)),
            "Failed to delete to-do list with ID {Id} via Web API. Status: {StatusCode}");

    private static readonly Action<ILogger, int, Exception?> HttpErrorDeletingValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(17, nameof(HttpErrorDeleting)),
            "HTTP error occurred while deleting to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> GeneralErrorDeletingValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(18, nameof(GeneralErrorDeleting)),
            "General error occurred while deleting to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> UpdatingValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(19, nameof(Updating)),
            "Updating to-do list with ID {Id} via Web API.");

    private static readonly Action<ILogger, int, string, Exception?> UpdateFailedValue =
        LoggerMessage.Define<int, string>(
            LogLevel.Warning,
            new EventId(20, nameof(UpdateFailed)),
            "Failed to update to-do list with ID {Id} via Web API. Status: {StatusCode}");

    private static readonly Action<ILogger, int, Exception?> UpdatedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(21, nameof(Updated)),
            "Updated to-do list with ID {Id} via Web API.");

    private static readonly Action<ILogger, int, Exception?> HttpErrorUpdatingValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(22, nameof(HttpErrorUpdating)),
            "HTTP error occurred while updating to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> GeneralErrorUpdatingValue =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(23, nameof(GeneralErrorUpdating)),
            "General error occurred while updating to-do list with ID {Id}.");

    public static void RequestingAll(ILogger logger) => RequestingAllValue(logger, null);

    public static void ReceivedCount(ILogger logger, int count) => ReceivedCountValue(logger, count, null);

    public static void RequestingById(ILogger logger, int id) => RequestingByIdValue(logger, id, null);

    public static void ReceivedById(ILogger logger, int id) => ReceivedByIdValue(logger, id, null);

    public static void NotFound(ILogger logger, int id) => NotFoundValue(logger, id, null);

    public static void HttpErrorGettingAll(ILogger logger, Exception ex) => HttpErrorGettingAllValue(logger, ex);

    public static void GeneralErrorGettingAll(ILogger logger, Exception ex) => GeneralErrorGettingAllValue(logger, ex);

    public static void HttpErrorGettingById(ILogger logger, int id, Exception ex) => HttpErrorGettingByIdValue(logger, id, ex);

    public static void GeneralErrorGettingById(ILogger logger, int id, Exception ex) => GeneralErrorGettingByIdValue(logger, id, ex);

    public static void Adding(ILogger logger, string title) => AddingValue(logger, title, null);

    public static void Added(ILogger logger, int id) => AddedValue(logger, id, null);

    public static void HttpErrorAdding(ILogger logger, Exception ex) => HttpErrorAddingValue(logger, ex);

    public static void GeneralErrorAdding(ILogger logger, Exception ex) => GeneralErrorAddingValue(logger, ex);

    public static void Deleting(ILogger logger, int id) => DeletingValue(logger, id, null);

    public static void Deleted(ILogger logger, int id) => DeletedValue(logger, id, null);

    public static void DeleteFailed(ILogger logger, int id, string statusCode) => DeleteFailedValue(logger, id, statusCode, null);

    public static void HttpErrorDeleting(ILogger logger, int id, Exception ex) => HttpErrorDeletingValue(logger, id, ex);

    public static void GeneralErrorDeleting(ILogger logger, int id, Exception ex) => GeneralErrorDeletingValue(logger, id, ex);

    public static void Updating(ILogger logger, int id) => UpdatingValue(logger, id, null);

    public static void UpdateFailed(ILogger logger, int id, string statusCode) => UpdateFailedValue(logger, id, statusCode, null);

    public static void Updated(ILogger logger, int id) => UpdatedValue(logger, id, null);

    public static void HttpErrorUpdating(ILogger logger, int id, Exception ex) => HttpErrorUpdatingValue(logger, id, ex);

    public static void GeneralErrorUpdating(ILogger logger, int id, Exception ex) => GeneralErrorUpdatingValue(logger, id, ex);
}
