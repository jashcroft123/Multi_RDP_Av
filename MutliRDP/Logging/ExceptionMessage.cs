using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Logging;

public class ExceptionMessage(Exception exception) : ValueChangedMessage<Exception>(exception);