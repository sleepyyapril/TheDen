namespace Content.Server.ServerUpdates;

public sealed partial class ServerUpdateManager
{
    public void SoftRestart(string customMessage)
    {
        var localizedPrefix = Loc.GetString("server-updates-received-custom",  ("message", customMessage));
        _chatManager.DispatchServerAnnouncement(localizedPrefix);
        _updateOnRoundEnd = true;
        ServerEmptyUpdateRestartCheck();
    }
}
