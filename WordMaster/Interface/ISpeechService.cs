namespace WordMaster.Interface
{
    /// <summary>
    /// Metni sesli okur (kelime telaffuzu)
    /// </summary>
    public interface ISpeechService
    {
        void Speak(string text);
    }
}
