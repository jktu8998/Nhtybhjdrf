namespace Core.Timing;

using Core.Models;


public static class BpmCalculator
{
    // elapsedSeconds — «чистое» время движения: caller обязан передавать время
    // без пауз на чекпоинтах, иначе ускорение будет отставать от ТЗ.
    public static double CalculateElapsedBpm(SessionSettings settings, double elapsedSeconds)
    {
        if (settings.StartBpm <= 0 || settings.EndBpm <= 0 || settings.TotalSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(settings),
                "BPM и длительность должны быть положительными.");

        // Clamp защищает от выхода за EndBpm: последний тик может прийти
        // на доли секунды позже TotalSeconds, а прогресс > 1 дал бы BPM выше финального.
        double progress = Math.Clamp(elapsedSeconds / settings.TotalSeconds, 0.0, 1.0);

        return settings.StartBpm *
               Math.Pow((double)settings.EndBpm / settings.StartBpm, progress);
    }

    // Единственное место, где BPM переводится в секунды между тиками.
    // Метроном планирует абсолютные времена тиков через эту функцию.
    public static double IntervalSeconds(double bpm) => 60.0 / bpm;
}