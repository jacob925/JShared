namespace JShared
{
   public class EventAwaiter
    {
        private EventWaitHandle _eventHandle;
        private TaskCompletionSource<bool> _tcs;

        public EventAwaiter(EventWaitHandle eventHandle)
        {
            _eventHandle = eventHandle;
            _tcs = new TaskCompletionSource<bool>();

            // Register a handler (or a thread waiting on the handle)
            // In a real application, you might use a dedicated thread
            // or a background task to wait on the EventWaitHandle
            // and then signal the TaskCompletionSource.
            Task.Run(() =>
            {
                _eventHandle.WaitOne(); // Blocks until the event is signaled
                _tcs.SetResult(true); // Signal the TaskCompletionSource
            });
        }

        public Task AwaitEventAsync()
        {
            return _tcs.Task;
        }
    }
}