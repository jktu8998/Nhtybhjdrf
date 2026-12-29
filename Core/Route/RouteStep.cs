using Core.Models;

namespace Core.Route;


// IsRepeat = направление совпадает с предыдущим шагом этого отрезка.
// По этому флагу UI гасит стрелку на 60 мс перед новым тиком (ТЗ, пассивный режим).
// Флаг живёт здесь, а не в UI: сравнение с прошлым направлением — часть маршрута,
// UI только реагирует и не хранит состояние игры.
public readonly record struct RouteStep(Direction Direction, bool IsRepeat);