using System.Diagnostics;

namespace Helpers
{
    public static class EnsureSingleHelper
    {
        public static bool IsWorking { get; set; }
        public static async void EnsureSingle(Func<Task> action)
        {
            if (IsWorking)
            {
                Debug.WriteLine("Stopped multiple actions");
                return;
            }

            IsWorking = true;
            await Task.Yield();

            try
            {
                await action();
                await Task.Yield();
            }
            finally
            {
                IsWorking = false;
            }
        }
    }
}
