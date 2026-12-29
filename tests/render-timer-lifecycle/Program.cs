using Avalonia.Rendering;

if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Expected old or new.");
var expectedNew = args[0] == "new";
var type = typeof(SleepLoopRenderTimer);
if (type.Assembly.GetName().Version != new Version(12, 2, expectedNew ? 2 : 1, 0))
    throw new Exception("Unexpected Avalonia assembly version.");
// Implementation-only reflection, NOT an application API. Reference assemblies hide these members.
var timer = Activator.CreateInstance(type, 60) ?? throw new Exception("Timer not created");
var tick = type.GetProperty("Tick") ?? throw new Exception("Tick property not present.");
void SetTick(Action<TimeSpan>? value) => tick.SetValue(timer, value);
var first = new TaskCompletionSource<Thread>(TaskCreationOptions.RunContinuationsAsynchronously);
SetTick(_ => first.TrySetResult(Thread.CurrentThread));
var thread = await first.Task.WaitAsync(TimeSpan.FromSeconds(5));
if (!thread.IsBackground) throw new Exception("Expected a background timer thread.");

SetTick(null);
if (thread.Join(TimeSpan.FromMilliseconds(250)))
    throw new Exception("Removing Tick unexpectedly ended the render thread.");
var resumed = new TaskCompletionSource<Thread>(TaskCreationOptions.RunContinuationsAsynchronously);
SetTick(_ => resumed.TrySetResult(Thread.CurrentThread));
if (!ReferenceEquals(thread, await resumed.Task.WaitAsync(TimeSpan.FromSeconds(5))))
    throw new Exception("Expected the same thread after resuming.");
SetTick(null);

var disposable = (object)timer as IDisposable;
if ((disposable != null) != expectedNew)
    throw new Exception("Unexpected IDisposable availability.");
Console.WriteLine($"assembly={type.Assembly.GetName().Version}; pausedAlive={thread.IsAlive}; resumedSameThread=true; disposable={disposable != null}");
if (disposable != null)
{
    disposable.Dispose();
    if (!thread.Join(TimeSpan.FromSeconds(5))) throw new Exception("Timer thread failed to exit.");
    SetTick(_ => throw new Exception("Disposed timer restarted."));
    if (tick.GetValue(timer) != null || thread.IsAlive) throw new Exception("Unexpected restart.");
    Console.WriteLine("disposedJoined=true; subsequent non-null Tick rejected");
}
