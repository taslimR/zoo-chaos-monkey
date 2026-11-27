using UnityEngine;
using ZooChaos.Core;

namespace ZooChaos.Utils
{
    /// <summary>
    /// Short device vibrations for pranks, catches, coins, and results. The user
    /// setting and the platform are both checked so calls are safe to sprinkle
    /// through gameplay code: desktop and Editor runs simply do nothing.
    /// </summary>
    public static class Haptics
    {
        /// <summary>True when the setting allows vibration on a device that has it.</summary>
        public static bool ShouldVibrate(bool settingEnabled, bool mobilePlatform)
        {
            return settingEnabled && mobilePlatform;
        }

        /// <summary>Current profile and platform decide whether a pulse is issued.</summary>
        public static bool IsEnabled
        {
            get
            {
                GameManager manager = GameManager.Instance;
                bool settingEnabled = manager == null || manager.Save == null || manager.Save.vibrationEnabled;
                return ShouldVibrate(settingEnabled, Application.isMobilePlatform);
            }
        }

        /// <summary>Soft acknowledgement, e.g. a coin or a successful prank.</summary>
        public static void Light()
        {
            Vibrate();
        }

        /// <summary>Confirmation, e.g. a level completed.</summary>
        public static void Medium()
        {
            Vibrate();
        }

        /// <summary>Strong warning, e.g. a keeper catch or a failed level.</summary>
        public static void Heavy()
        {
            Vibrate();
        }

        private static void Vibrate()
        {
            if (!IsEnabled)
            {
                return;
            }

            Handheld.Vibrate();
        }
    }
}
