using Core.Game;
using Core.Models;

namespace Core.Route;

public interface IRouteGenerator
{
    // Генератор только ПРЕДЛАГАЕТ ход. Применяет его GameSession через
    // GameState.TryApplyMove — единственная точка изменения состояния,
    // общая для пассивного и активного режимов.
    RouteStep Next(GameState state, SessionSettings settings);

    // Вызывается на закрытии чекпоинта: одинаковые стрелки на стыке разных
    // отрезков разделять гашением не нужно — между ними и так была пауза с сеткой.
    void ResetRepeat();
}