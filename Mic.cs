using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace AsistentePC;

// Graba tu voz y Groq (Whisper) la pasa a texto
static class Mic
{
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)] static extern int mciSendString(string command, System.Text.StringBuilder? result, int size, IntPtr callback);
    public static bool Recording { get; private set; }
    static readonly string File_ = Path.Combine(Path.GetTempPath(), "asistente.wav");

    static void Mci(string command)
    {
        if (mciSendString(command, null, 0, IntPtr.Zero) != 0)
            throw new InvalidOperationException("No pude usar el micrófono. Revisa Sonido > Entrada.");
    }

    public static void Start()
    {
        mciSendString("close rec", null, 0, IntPtr.Zero);
        Mci("open new type waveaudio alias rec");
        mciSendString("set rec bitspersample 16 channels 1 samplespersec 16000 bytespersec 32000 alignment 2", null, 0, IntPtr.Zero);
        Mci("record rec");
        Recording = true;
    }

    public static async Task<string> Stop()
    {
        Recording = false;
        Mci("stop rec");
        Mci($"save rec \"{File_}\"");
        Mci("close rec");
        var audio = await File.ReadAllBytesAsync(File_);
        File.Delete(File_);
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
