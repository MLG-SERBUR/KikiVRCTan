namespace KikitanTranslator.Base.Outputs;

public interface IOutput
{
    public void Send(string recognized, string translated, bool final);
    public void SendManual(string recognized, string translated) => Send(recognized, translated, true);
    public void ManualSendFailed() { }
    public bool IsDelayed();
}
