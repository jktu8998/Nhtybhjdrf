using Core.Models;

namespace Core.Timing;

using System.Diagnostics;


public sealed class Metronome : IMetronome
{
    // На Windows Thread.Sleep(1) реально спит до ~15 мс (гранулярность системного таймера).
    // Поэтому последние ~16 мс до тика дожидаемся спином — иначе тики будут плавать на 10+ мс.
    private const double SpinThresholdMs = 16.0;

    private readonly SessionSettings _settings;
    private readonly int _countInTicks;
    private readonly Stopwatch _clock = new();

    private Thread? _thread;
    private volatile bool _paused;
    private volatile bool _stopped;
    private double _currentBpm;
    private double _countInEndSeconds;

    public event Action<int>? CountInTick;
    public event Action<int>? Tick;

    public Metronome(SessionSettings settings, int countInTicks = 4)
    {
        _settings = settings;
        _countInTicks = countInTicks;
    }

    public double CurrentBpm => Volatile.Read(ref _currentBpm);

    public double ElapsedSeconds =>
        Math.Max(0, _clock.Elapsed.TotalSeconds - _countInEndSeconds);

    public void Start()
    {
        if (_thread is not null)
            throw new InvalidOperationException("Метроном уже запущен.");

        double startInterval = BpmCalculator.IntervalSeconds(_settings.StartBpm);
        _countInEndSeconds = _countInTicks * startInterval;
        Volatile.Write(ref _currentBpm, _settings.StartBpm);

        _thread = new Thread(Run)
        {
            IsBackground = true,               // не держит процесс при выходе
            Priority = ThreadPriority.Highest, // тик важнее фоновой работы GC/UI
            Name = "Metronome"
        };

        _clock.Start();
        _thread.Start();
    }

    // Без lock'ов: Pause/Resume безопасно вызывать из любого потока,
    // включая обработчик Tick (сессия будет ставить паузу прямо по тику чекпоинта).
    public void Pause()
    {
        _paused = true;
        _clock.Stop(); // замораживает и ElapsedSeconds, и ожидание следующего тика
    }

    public void Resume()
    {
        _clock.Start();
        _paused = false;
    }

    public void Stop()
    {
        _stopped = true;
        _thread?.Join();
        _thread = null;
        _clock.Stop();
    }

    public void Dispose() => Stop();

    private void Run()
    {
        double startInterval = BpmCalculator.IntervalSeconds(_settings.StartBpm);

        // Расписание в double-секундах, а не в целых тиках Stopwatch:
        // округление на каждом тике иначе накапливалось бы в дрейф.
        double nextDue = 0; // первый подготовительный тик — сразу
        int countInIndex = 0;
        int tickIndex = 0;

        while (!_stopped)
        {
            WaitUntil(nextDue);
            if (_stopped) break;

            if (countInIndex < _countInTicks)
            {
                CountInTick?.Invoke(countInIndex++);

                // Переход к движению: якорим ровно на конец count-in,
                // чтобы накопленная погрешность double не сдвинула первый тик движения.
                nextDue = countInIndex == _countInTicks
                    ? _countInEndSeconds
                    : nextDue + startInterval;
            }
            else
            {
                // BPM считается от ЗАПЛАНИРОВАННОГО времени тика, не от фактического now:
                // расписание детерминировано и не зависит от опозданий обработчиков.
                double elapsedAtTick = nextDue - _countInEndSeconds;
                double bpm = BpmCalculator.CalculateElapsedBpm(_settings, elapsedAtTick);
                Volatile.Write(ref _currentBpm, bpm);

                Tick?.Invoke(tickIndex++);

                double interval = BpmCalculator.IntervalSeconds(bpm);
                nextDue += interval; // абсолютная сетка: от прошлого due, не от now

                // Защита от залпа: если поток завис (GC, сон ОС) больше чем на интервал,
                // не догоняем пропущенные тики серией — это сломало бы упражнение.
                // Переякориваемся на now и продолжаем с текущим темпом.
                double now = _clock.Elapsed.TotalSeconds;
                if (nextDue <= now)
                    nextDue = now + interval;
            }
        }
    }

    private void WaitUntil(double dueSeconds)
    {
        while (!_stopped)
        {
            if (_paused)
            {
                Thread.Sleep(1); // на паузе CPU не жжём; расписание заморожено вместе с _clock
                continue;
            }

            double remainingMs = (dueSeconds - _clock.Elapsed.TotalSeconds) * 1000.0;
            if (remainingMs <= 0)
                return;

            if (remainingMs > SpinThresholdMs)
                Thread.Sleep(1); // грубое ожидание, отдаём кванты планировщику
            else
                SpinWait.SpinUntil(() =>
                    _stopped || _paused ||
                    _clock.Elapsed.TotalSeconds >= dueSeconds); // точная доводка
        }
    }
}