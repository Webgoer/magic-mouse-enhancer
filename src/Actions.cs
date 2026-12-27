namespace MagicMouseEnhancer.Core {
    /// <summary>Actions that can be bound to two-finger swipe gestures.</summary>
    public enum GestureAction {
        None = 0,
        Back = 1,          // Alt+Left
        Forward = 2,       // Alt+Right
        TaskView = 3,      // Win+Tab
        ShowDesktop = 4,   // Win+D
        PageUp = 5,
        PageDown = 6,
        Home = 7,
        End = 8,
        DesktopLeft = 9,   // Ctrl+Win+Left — switch virtual desktop
        DesktopRight = 10, // Ctrl+Win+Right — switch virtual desktop
        BrowserBack = 11,  // XBUTTON1 (4th button)
        BrowserForward = 12 // XBUTTON2 (5th button)
    }

    public static class GestureActionNames {
        public static string Name(GestureAction a) {
            switch (a) {
                case GestureAction.None: return "Ничего";
                case GestureAction.Back: return "Назад (Alt+←)";
                case GestureAction.Forward: return "Вперёд (Alt+→)";
                case GestureAction.TaskView: return "Представление задач (Win+Tab)";
                case GestureAction.ShowDesktop: return "Показать рабочий стол (Win+D)";
                case GestureAction.PageUp: return "Страница вверх (PgUp)";
                case GestureAction.PageDown: return "Страница вниз (PgDn)";
                case GestureAction.Home: return "В начало (Home)";
                case GestureAction.End: return "В конец (End)";
                case GestureAction.DesktopLeft: return "Рабочий стол слева (Ctrl+Win+←)";
                case GestureAction.DesktopRight: return "Рабочий стол справа (Ctrl+Win+→)";
                case GestureAction.BrowserBack: return "Назад в браузере (4-я кнопка мыши)";
                case GestureAction.BrowserForward: return "Вперёд в браузере (5-я кнопка мыши)";
                default: return a.ToString();
            }
        }

        public static GestureAction[] All {
            get {
                return new GestureAction[] {
                    GestureAction.None,
                    GestureAction.Back,
                    GestureAction.Forward,
                    GestureAction.TaskView,
                    GestureAction.ShowDesktop,
                    GestureAction.DesktopLeft,
                    GestureAction.DesktopRight,
                    GestureAction.BrowserBack,
                    GestureAction.BrowserForward,
                    GestureAction.PageUp,
                    GestureAction.PageDown,
                    GestureAction.Home,
                    GestureAction.End
                };
            }
        }
    }
}
