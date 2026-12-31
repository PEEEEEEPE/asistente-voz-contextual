using System.IO;
using System.Net.Http;
using System.Text.Json;
using NAudio.Wave;

namespace AsistentePC;

// Graba tu voz y Groq (Whisper) la pasa a texto
static class Mic
{
    public static bool Recording { get; private set; }
    static WaveInEvent? input;
    static MemoryStream? data;
    static WaveFileWriter? writer;
    static TaskCompletionSource? stopped;

    // done se llama una vez, cuando dejas de hablar
    public static void Start(Action done)
    {
        Cancel();
        var device = new WaveInEvent { WaveFormat = new WaveFormat(16000, 16, 1), BufferMilliseconds = 100 };
        var memory = new MemoryStream();
        var wave = new WaveFileWriter(memory, device.WaveFormat);
        var end = new TaskCompletionSource();
        var silence = new Silence();
        bool told = false;
        device.DataAvailable += (_, e) =>
        {
            if (!wave.CanWrite) return;
            wave.Write(e.Buffer, 0, e.BytesRecorded);
            int peak = 0;
            for (int i = 0; i + 1 < e.BytesRecorded; i += 2) peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(e.Buffer, i)));
            if (silence.Ended(peak, e.BytesRecorded / 32) && !told && input == device) { told = true; done(); }
        };
        device.RecordingStopped += (_, _) => end.TrySetResult();
        try { device.StartRecording(); }
        catch (Exception)
        {
            device.Dispose();
            throw new InvalidOperationException("No pude usar el micrófono. Revisa Sonido > Entrada.");
        }
        input = device; data = memory; writer = wave; stopped = end;
        Recording = true;
    }

    // Cierra el micrófono sin enviar nada
    public static void Cancel()
    {
        if (!Recording) return;
        Recording = false;
        var device = input!;
        input = null;
        device.RecordingStopped += (_, _) => device.Dispose(); // se libera cuando ya paró
        device.StopRecording();
    }

    public static async Task<string> Stop()
    {
        Recording = false;
        var device = input!;
        var memory = data!;
        var wave = writer!;
        var end = stopped!;
        input = null;
        device.StopRecording();
        await end.Task; // llegan los últimos trocitos
        device.Dispose();
        wave.Dispose(); // termina la cabecera del .wav
        var audio = memory.ToArray();
        // Si no se oye nada, no se gasta cupo
        int peak = 0;
        for (int i = 44; i + 1 < audio.Length; i += 2) peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(audio, i)));
        if (peak < 800) throw new InvalidOperationException("No te escuché. Habla más cerca del micrófono.");
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new("Bearer", Environment.GetEnvironmentVariable("AI_KEY"));
        using var form = new MultipartFormDataContent
        {
            { new ByteArrayContent(audio), "file", "voz.wav" },
            { new StringContent("whisper-large-v3-turbo"), "model" },
            { new StringContent("es"), "language" }
        };
        using var response = await http.PostAsync("https://api.groq.com/openai/v1/audio/transcriptions", form);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"No pude entender el audio (error {(int)response.StatusCode}).");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("text").GetString()?.Trim() ?? "";
    }
}
