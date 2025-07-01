namespace TodoListApp.WebApp.Controllers.Logging;

internal static class WebAppTodoListControllerLogging
{
    private static readonly Action<ILogger, Exception?> IndexRequestedValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1, nameof(IndexRequested)),
            "Index page requested.");

    private static readonly Action<ILogger, int, Exception?> IndexReturnedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(2, nameof(IndexReturned)),
            "Index page returned with {Count} items.");

    private static readonly Action<ILogger, Exception?> AddGetRequestedValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(3, nameof(AddGetRequested)),
            "Add GET requested.");

    private static readonly Action<ILogger, Exception?> AddPostRequestedValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(4, nameof(AddPostRequested)),
            "Add POST requested.");

    private static readonly Action<ILogger, Exception?> AddPostModelInvalidValue =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(5, nameof(AddPostModelInvalid)),
            "Add POST model state invalid.");

    private static readonly Action<ILogger, Exception?> AddPostSucceededValue =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(6, nameof(AddPostSucceeded)),
            "Add POST succeeded.");

    private static readonly Action<ILogger, int, Exception?> DeleteGetRequestedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(7, nameof(DeleteGetRequested)),
            "Delete GET requested for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeleteGetModelInvalidValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(8, nameof(DeleteGetModelInvalid)),
            "Delete GET model state invalid for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeleteGetNotFoundValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(9, nameof(DeleteGetNotFound)),
            "Delete GET not found for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeleteGetReturnedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(10, nameof(DeleteGetReturned)),
            "Delete GET returned for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeletePostRequestedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(11, nameof(DeletePostRequested)),
            "Delete POST requested for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeletePostModelInvalidValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(12, nameof(DeletePostModelInvalid)),
            "Delete POST model state invalid for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> DeletePostSucceededValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(13, nameof(DeletePostSucceeded)),
            "Delete POST succeeded for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditGetRequestedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(14, nameof(EditGetRequested)),
            "Edit GET requested for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditGetInvalidIdValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(15, nameof(EditGetInvalidId)),
            "Edit GET invalid ID: {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditGetModelInvalidValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(16, nameof(EditGetModelInvalid)),
            "Edit GET model state invalid for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditGetNotFoundValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(17, nameof(EditGetNotFound)),
            "Edit GET not found for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditGetReturnedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(18, nameof(EditGetReturned)),
            "Edit GET returned for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditPostRequestedValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(19, nameof(EditPostRequested)),
            "Edit POST requested for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditPostModelInvalidValue =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(20, nameof(EditPostModelInvalid)),
            "Edit POST model state invalid for ID {Id}.");

    private static readonly Action<ILogger, int, Exception?> EditPostSucceededValue =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(21, nameof(EditPostSucceeded)),
            "Edit POST succeeded for ID {Id}.");

    public static void IndexRequested(ILogger logger) => IndexRequestedValue(logger, null);

    public static void IndexReturned(ILogger logger, int count) => IndexReturnedValue(logger, count, null);

    public static void AddGetRequested(ILogger logger) => AddGetRequestedValue(logger, null);

    public static void AddPostRequested(ILogger logger) => AddPostRequestedValue(logger, null);

    public static void AddPostModelInvalid(ILogger logger) => AddPostModelInvalidValue(logger, null);

    public static void AddPostSucceeded(ILogger logger) => AddPostSucceededValue(logger, null);

    public static void DeleteGetRequested(ILogger logger, int id) => DeleteGetRequestedValue(logger, id, null);

    public static void DeleteGetModelInvalid(ILogger logger, int id) => DeleteGetModelInvalidValue(logger, id, null);

    public static void DeleteGetNotFound(ILogger logger, int id) => DeleteGetNotFoundValue(logger, id, null);

    public static void DeleteGetReturned(ILogger logger, int id) => DeleteGetReturnedValue(logger, id, null);

    public static void DeletePostRequested(ILogger logger, int id) => DeletePostRequestedValue(logger, id, null);

    public static void DeletePostModelInvalid(ILogger logger, int id) => DeletePostModelInvalidValue(logger, id, null);

    public static void DeletePostSucceeded(ILogger logger, int id) => DeletePostSucceededValue(logger, id, null);

    public static void EditGetRequested(ILogger logger, int id) => EditGetRequestedValue(logger, id, null);

    public static void EditGetInvalidId(ILogger logger, int id) => EditGetInvalidIdValue(logger, id, null);

    public static void EditGetModelInvalid(ILogger logger, int id) => EditGetModelInvalidValue(logger, id, null);

    public static void EditGetNotFound(ILogger logger, int id) => EditGetNotFoundValue(logger, id, null);

    public static void EditGetReturned(ILogger logger, int id) => EditGetReturnedValue(logger, id, null);

    public static void EditPostRequested(ILogger logger, int id) => EditPostRequestedValue(logger, id, null);

    public static void EditPostModelInvalid(ILogger logger, int id) => EditPostModelInvalidValue(logger, id, null);

    public static void EditPostSucceeded(ILogger logger, int id) => EditPostSucceededValue(logger, id, null);
}
