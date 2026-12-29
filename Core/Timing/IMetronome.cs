namespace Core.Timing;


public interface IMetronome : IDisposable
{
    // Подготовительные тики (count-in): идут в стартовом BPM,
    // «чистое» время движения во время них не течёт. Индекс с 0.
    event Action<int>? CountInTick;

    // Тики движения. Индекс с 0; первый тик — ровно в конце count-in.
    event Action<int>? Tick;

    double CurrentBpm { get; }

    // «Чистое» время движения: без count-in и без пауз.
    // GameSession использует его и для общего таймера, и для чекпоинтов —
    // один источник правды, чтобы таймеры не разъезжались.
    double ElapsedSeconds { get; }

    void Start();
    void Pause();
    void Resume();
    void Stop();
}