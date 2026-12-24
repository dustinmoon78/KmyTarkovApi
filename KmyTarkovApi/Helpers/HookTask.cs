using System;
using System.Threading.Tasks;
using BepInEx.Logging;
using SPTushonka.Reflection.Il2Cpp;

namespace KmyTarkovApi.Helpers
{
    /// <summary>
    ///     Waits for the tasks async game methods return, an exception in an async void hook would close the game
    /// </summary>
    internal static class HookTask
    {
        private static readonly ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource(nameof(HookTask));

        public static async void Then(Il2CppSystem.Threading.Tasks.Task task, Action action)
        {
            //No task if another mod skipped the original method
            if (task == null)
                return;

            try
            {
                await task.AsManaged();

                action();
            }
            catch (TaskCanceledException)
            {
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
            }
        }

        public static void Then<T>(Il2CppSystem.Threading.Tasks.Task<T> task, Action<T> action)
        {
            Then((Il2CppSystem.Threading.Tasks.Task)task, () => action(task.Result));
        }
    }
}
