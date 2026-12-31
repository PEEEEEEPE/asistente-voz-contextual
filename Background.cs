namespace AsistentePC;

// Hace las búsquedas lentas en otro hilo para que la burbuja no se congele
static class Background
{
    public static Task<T> Run<T>(Func<T> work)
    {
        var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try { result.SetResult(work()); }
            catch (Exception ex) { result.SetException(ex); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA); // Shell.Application lo necesita
        thread.Start();
        return result.Task;
    }
}
