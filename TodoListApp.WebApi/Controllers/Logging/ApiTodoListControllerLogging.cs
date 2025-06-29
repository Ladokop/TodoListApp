namespace TodoListApp.WebApi.Controllers.Logging;

internal static class ApiTodoListControllerLogging
{
    private static readonly Action<ILogger, int, Exception?> LogRetrievedTodoLists =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(1, nameof(LogRetrievedTodoLists)),
            "Retrieved {Count} to-do lists.");

    private static readonly Action<ILogger, Exception?> LogGettingAllTodoLists =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(2, nameof(LogGettingAllTodoLists)),
            "Getting all to-do lists.");

    private static readonly Action<ILogger, int, Exception?> LogAddedTodoList =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(3, nameof(LogAddedTodoList)),
            "Added new to-do list with id {Id}.");

    private static readonly Action<ILogger, int, Exception?> LogDeletedTodoList =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(4, nameof(LogDeletedTodoList)),
            "Deleted to-do list with id {Id}.");

    private static readonly Action<ILogger, int, Exception?> LogUpdatedTodoList =
        LoggerMessage.Define<int>(
            LogLevel.Information,
            new EventId(5, nameof(LogUpdatedTodoList)),
            "Updated to-do list with id {Id}.");

    private static readonly Action<ILogger, Exception?> LogAddCalledWithNullModel =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(10, nameof(LogAddCalledWithNullModel)),
            "Add called with null model.");

    private static readonly Action<ILogger, Exception?> LogAddCalledWithMissingTitle =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(11, nameof(LogAddCalledWithMissingTitle)),
            "Add called with missing title.");

    private static readonly Action<ILogger, Exception?> LogErrorAddingTodoList =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(12, nameof(LogErrorAddingTodoList)),
            "Error occurred while adding a new to-do list.");

    private static readonly Action<ILogger, int, Exception?> LogDeleteCalledWithInvalidId =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(13, nameof(LogDeleteCalledWithInvalidId)),
            "Delete called with invalid id: {Id}.");

    private static readonly Action<ILogger, int, Exception?> LogTodoListNotFoundForDeletion =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(14, nameof(LogTodoListNotFoundForDeletion)),
            "To-do list with id {Id} not found for deletion.");

    private static readonly Action<ILogger, int, Exception?> LogErrorDeletingTodoList =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(15, nameof(LogErrorDeletingTodoList)),
            "Error occurred while deleting to-do list with id {Id}.");

    private static readonly Action<ILogger, Exception?> LogUpdateCalledWithNullModel =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(16, nameof(LogUpdateCalledWithNullModel)),
            "Update called with null model.");

    private static readonly Action<ILogger, int, int, Exception?> LogUpdateCalledWithMismatchedId =
        LoggerMessage.Define<int, int>(
            LogLevel.Warning,
            new EventId(17, nameof(LogUpdateCalledWithMismatchedId)),
            "Update called with mismatched id: {Id} (URL) vs {ModelId} (body).");

    private static readonly Action<ILogger, Exception?> LogUpdateCalledWithMissingTitle =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(18, nameof(LogUpdateCalledWithMissingTitle)),
            "Update called with missing title.");

    private static readonly Action<ILogger, int, Exception?> LogTodoListNotFoundForUpdate =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(19, nameof(LogTodoListNotFoundForUpdate)),
            "To-do list with id {Id} not found for update.");

    private static readonly Action<ILogger, int, Exception?> LogErrorUpdatingTodoList =
        LoggerMessage.Define<int>(
            LogLevel.Error,
            new EventId(20, nameof(LogErrorUpdatingTodoList)),
            "Error occurred while updating to-do list with id {Id}.");

    public static void RetrievedTodoLists(ILogger logger, int count) =>
        LogRetrievedTodoLists(logger, count, null);

    public static void GettingAllTodoLists(ILogger logger) =>
        LogGettingAllTodoLists(logger, null);

    public static void AddedTodoList(ILogger logger, int id) =>
        LogAddedTodoList(logger, id, null);

    public static void DeletedTodoList(ILogger logger, int id) =>
        LogDeletedTodoList(logger, id, null);

    public static void UpdatedTodoList(ILogger logger, int id) =>
        LogUpdatedTodoList(logger, id, null);

    public static void AddCalledWithNullModel(ILogger logger) =>
        LogAddCalledWithNullModel(logger, null);

    public static void AddCalledWithMissingTitle(ILogger logger) =>
        LogAddCalledWithMissingTitle(logger, null);

    public static void ErrorAddingTodoList(ILogger logger, Exception ex) =>
        LogErrorAddingTodoList(logger, ex);

    public static void DeleteCalledWithInvalidId(ILogger logger, int id) =>
        LogDeleteCalledWithInvalidId(logger, id, null);

    public static void TodoListNotFoundForDeletion(ILogger logger, int id) =>
        LogTodoListNotFoundForDeletion(logger, id, null);

    public static void ErrorDeletingTodoList(ILogger logger, int id, Exception ex) =>
        LogErrorDeletingTodoList(logger, id, ex);

    public static void UpdateCalledWithNullModel(ILogger logger) =>
        LogUpdateCalledWithNullModel(logger, null);

    public static void UpdateCalledWithMismatchedId(ILogger logger, int id, int modelId) =>
        LogUpdateCalledWithMismatchedId(logger, id, modelId, null);

    public static void UpdateCalledWithMissingTitle(ILogger logger) =>
        LogUpdateCalledWithMissingTitle(logger, null);

    public static void TodoListNotFoundForUpdate(ILogger logger, int id) =>
        LogTodoListNotFoundForUpdate(logger, id, null);

    public static void ErrorUpdatingTodoList(ILogger logger, int id, Exception ex) =>
        LogErrorUpdatingTodoList(logger, id, ex);
}
