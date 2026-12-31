namespace AsistentePC;

// Decide cuándo dejaste de hablar, mirando el volumen de cada trocito de audio
class Silence
{
    const int Wait = 6000, Pause = 1400, Max = 30000; // milisegundos
    int total, quiet, floor = int.MaxValue;
    bool heard;

    // Devuelve true cuando hay que cerrar el micrófono
    public bool Ended(int peak, int ms)
    {
        total += ms;
        floor = Math.Min(floor, peak); // ruido de fondo
        if (peak > Math.Clamp(floor * 3, 800, 2500)) { heard = true; quiet = 0; }
        else quiet += ms;
        return total >= Max || (heard ? quiet >= Pause : total >= Wait);
    }
}
