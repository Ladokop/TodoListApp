using Microsoft.Extensions.Logging;

namespace TodoListApp.Services.Implementations.Logging;
internal static class DatabaseServiceLogging
{
    private static readonly Action<ILogger, Exception?> GettingAllValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1, nameof(GettingAll)),
            "Getting all to-do lists from the database.");

    private static readonly Action<ILogger, int, Exception?> RetrievedCountValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(2, nameof(RetrievedCount)),
            "Retrieved {Count} to-do lists from the database.");

    private static readonly Action<ILogger, int, Exception?> GettingByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(3, nameof(GettingById)),
            "Getting to-do list with ID {Id} from the database.");

    private static readonly Action<ILogger, int, Exception?> RetrievedByIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(4, nameof(RetrievedById)),
            "To-do list with ID {Id} retrieved.");

    private static readonly Action<ILogger, int, Exception?> NotFoundValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(5, nameof(NotFound)),
            "To-do list with ID {Id} not found.");

    private static readonly Action<ILogger, string, Exception?> AddingValue =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(6, nameof(Adding)),
            "Adding new to-do list with title '{Title}'.");

    private static readonly Action<ILogger, int, Exception?> AddedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(7, nameof(Added)),
            "Added to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeletingValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(8, nameof(Deleting)),
            "Deleting to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> NotFoundForDeletionValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(9, nameof(NotFoundForDeletion)),
            "To-do list with ID {Id} not found for deletion.");

    private static readonly Action<ILogger, int, Exception?> DeletedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(10, nameof(Deleted)),
            "Deleted to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> UpdatingValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(11, nameof(Updating)),
            "Updating to-do list with ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> NotFoundForUpdateValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(12, nameof(NotFoundForUpdate)),
            "To-do list with ID {Id} not found for update.");

    private static readonly Action<ILogger, int, Exception?> UpdatedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(13, nameof(Updated)),
            "Updated to-do list with ID {Id}.");

    public static void GettingAll(ILogger logger) => GettingAllValue(logger, null);

    public static void RetrievedCount(ILogger logger, int count) => RetrievedCountValue(logger, count, null);

    public static void GettingById(ILogger logger, int id) => GettingByIdValue(logger, id, null);

    public static void RetrievedById(ILogger logger, int id) => RetrievedByIdValue(logger, id, null);

    public static void NotFound(ILogger logger, int id) => NotFoundValue(logger, id, null);

    public static void Adding(ILogger logger, string title) => AddingValue(logger, title, null);

    public static void Added(ILogger logger, int id) => AddedValue(logger, id, null);

    public static void Deleting(ILogger logger, int id) => DeletingValue(logger, id, null);

    public static void NotFoundForDeletion(ILogger logger, int id) => NotFoundForDeletionValue(logger, id, null);

    public static void Deleted(ILogger logger, int id) => DeletedValue(logger, id, null);

    public static void Updating(ILogger logger, int id) => UpdatingValue(logger, id, null);

    public static void NotFoundForUpdate(ILogger logger, int id) => NotFoundForUpdateValue(logger, id, null);

    public static void Updated(ILogger logger, int id) => UpdatedValue(logger, id, null);
}
