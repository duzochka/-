using System;
using System.Collections.Generic;
using System.Text;

namespace Судоку
{
    public static class GameSettings
    {
        public static bool IsTimerEnabled { get; set; } = false;
        public static int CustomTimeInMinutes { get; set; } = 5;
        public static bool IsErrorsEnabled { get; set; } = false;
        public static int MaxAllowedErrors { get; set; } = 3;
        public static bool IsHighlightEnabled { get; set; } = true;
        public static bool IsADHDModeEnabled { get; set; } = false;
    }
}
