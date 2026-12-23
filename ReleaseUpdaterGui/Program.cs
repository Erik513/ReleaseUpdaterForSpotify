using ErikwnkCore;
using ErikwnkWFUI;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ReleaseUpdater.Core.Localization;
using ReleaseUpdater.Core.Models;
using ReleaseUpdater.Data.Storage;

namespace ReleaseUpdaterGui
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppDataPaths dataPaths = AppDataPaths.CreateDefault();

            // An exception nobody has caught is written to errors.log next to the settings and told in a
            // themed box. First of all, so it also covers the start itself.
            ErrorLog.Folder = dataPaths.BaseDirectory;
            UIStyles.Errors.HandleUnhandled();

            AppStrings.Register();
            ApplyPersistedLanguage(dataPaths);

            // Initialize before the mutex check too, so the "already running"
            // dialog below gets the same visual styles/DPI setup as the main
            // form instead of rendering unstyled.
            ApplicationConfiguration.Initialize();

            // Spotify green, since this app is Spotify-flavored.
            UIColors.SetAccent(UIAccentColors.Green);

            using (var guard = new SingleInstanceGuard("SpotifyReleaseUpdater_SingleInstance"))
            {
                if (!guard.IsFirstInstance)
                {
                    // The running window comes forward; the message is only for the case that there is none to bring.
                    if (!UIStyles.Forms.BringRunningInstanceForward())
                    {
                        MessageBox.Show(
                            AppLocalization.Get(AppStrings.ProgramAlreadyRunningMessage),
                            AppLocalization.Get(AppStrings.MainFormWindowTitle),
                            icon: MessageBoxIcon.Info);
                    }

                    return;
                }

                Application.Run(new MainForm());
            }
        }

        // Reads the saved language before any UI (including the
        // already-running dialog) is built, so that dialog and MainForm's
        // initial build both come up in the right language immediately -
        // MainForm's own settings load happens later, in OnShown, which is
        // too late for text built before the form is even shown.
        // At the very first start (no settings file yet) the language of Windows is taken and saved,
        // so that MainForm's load finds it too.
        private static void ApplyPersistedLanguage(AppDataPaths dataPaths)
        {
            try
            {
                JsonSettingsStore settingsStore = new(dataPaths);
                bool firstStart = !File.Exists(dataPaths.SettingsPath);
                ReleaseSettings settings = settingsStore.Load().Normalize();

                if (firstStart)
                {
                    settings.Language = UIStyles.SystemLanguage == UILanguage.German ? "German" : "English";
                    settingsStore.Save(settings);
                }

                UIStyles.SetLanguage(
                    string.Equals(settings.Language, "German", StringComparison.OrdinalIgnoreCase)
                        ? AppLanguage.German
                        : AppLanguage.English);
            }
            catch (Exception ex)
            {
                // Falls back to the default (English) if settings can't be read or written.
                ErrorLog.Write("Applying the saved language", ex);
            }
        }
    }
}
