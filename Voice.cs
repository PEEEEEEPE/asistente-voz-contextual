namespace AsistentePC;

// Lee en voz alta con las voces de Windows: el texto no sale de tu laptop
static class Voice
{
    static dynamic? voice;
    public static event Action? Started;
    public static bool Speaking => voice != null && voice.Status.RunningState != 1;

    public static void Speak(string text)
    {
        if (voice == null)
        {
            voice = Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice")!)!;
            // Prefiere una voz en español (México o España)
            var any = voice.GetVoices("Language=80A");
            if (any.Count > 0) voice.Voice = any.Item(0);
            else
            {
                any = voice.GetVoices("Language=C0A");
                if (any.Count > 0) voice.Voice = any.Item(0);
            }
        }
        voice.Speak(text, 3); // en segundo plano, cortando lo anterior
        Started?.Invoke();
    }

    public static void Stop() => voice?.Speak("", 3);
}
