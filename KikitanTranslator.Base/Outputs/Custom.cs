namespace KikitanTranslator.Base.Outputs;

public delegate void OnData(string recognized, string translated, bool final);

public class Custom(
    OnData onData,
    bool isDelayed,
    Action<string, string>? onManualData = null,
    Action? onManualSendFailed = null) : IOutput
{
    public void Send(string recognized, string translated, bool final) => onData(recognized, translated, final);

    public void SendManual(string recognized, string translated)
    {
        if (onManualData != null) onManualData(recognized, translated);
        else onData(recognized, translated, true);
    }

    public void ManualSendFailed() => onManualSendFailed?.Invoke();

    public bool IsDelayed() => isDelayed;
}
