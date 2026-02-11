using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Helpers
{
	public class WeakEventManager
	{
		private readonly Dictionary<string, List<Subscription>> _eventHandlers = new(StringComparer.Ordinal);

		public void AddEventHandler<TEventArgs>(EventHandler<TEventArgs> handler, [CallerMemberName] string eventName = "")
			where TEventArgs : EventArgs
		{
			if (eventName.IsEmpty())
				throw new ArgumentNullException(nameof(eventName));

			if (handler == null)
				throw new ArgumentNullException(nameof(handler));

			AddEventHandler(eventName, handler.Target, handler.GetMethodInfo());
		}

		public void AddEventHandler(Delegate? handler, [CallerMemberName] string eventName = "")
		{
			if (eventName.IsEmpty())
				throw new ArgumentNullException(nameof(eventName));

			if (handler == null)
				throw new ArgumentNullException(nameof(handler));

			AddEventHandler(eventName, handler.Target, handler.GetMethodInfo());
		}

		public void HandleEvent(object? sender, object? args, string eventName)
		{
			var toRaise = new List<(object? subscriber, MethodInfo handler)>();
			var toRemove = new List<Subscription>();

			if (_eventHandlers.TryGetValue(eventName, out List<Subscription>? target))
			{
				foreach (var subscription in target)
				{
					bool isStatic = subscription.Subscriber == null;
					if (isStatic)
					{
						// For a static method, we'll just pass null as the first parameter of MethodInfo.Invoke
						toRaise.Add((null, subscription.Handler));
						continue;
					}

					object? subscriber = subscription.Subscriber?.Target;

					if (subscriber == null)
						// The subscriber was collected, so there's no need to keep this subscription around
						toRemove.Add(subscription);
					else
						toRaise.Add((subscriber, subscription.Handler));
				}

				foreach (var subscription in toRemove)
				{
					target.Remove(subscription);
				}
			}

			foreach (var (subscriber, handler) in toRaise)
			{
				handler.Invoke(subscriber, [sender, args]);
			}
		}

		public void RemoveEventHandler<TEventArgs>(EventHandler<TEventArgs> handler, [CallerMemberName] string eventName = "")
			where TEventArgs : EventArgs
		{
			if (eventName.IsEmpty())
				throw new ArgumentNullException(nameof(eventName));

			if (handler == null)
				throw new ArgumentNullException(nameof(handler));

			RemoveEventHandler(eventName, handler.Target, handler.GetMethodInfo());
		}

		public void RemoveEventHandler(Delegate? handler, [CallerMemberName] string eventName = "")
		{
			if (eventName.IsEmpty())
				throw new ArgumentNullException(nameof(eventName));

			if (handler == null)
				throw new ArgumentNullException(nameof(handler));

			RemoveEventHandler(eventName, handler.Target, handler.GetMethodInfo());
		}

		private void AddEventHandler(string eventName, object? handlerTarget, MethodInfo methodInfo)
		{
			if (!_eventHandlers.TryGetValue(eventName, out List<Subscription>? targets))
			{
				targets = [];
				_eventHandlers.Add(eventName, targets);
			}

			if (handlerTarget == null)
			{
				// This event handler is a static method
				targets.Add(new Subscription(null, methodInfo));
				return;
			}

			targets.Add(new Subscription(new WeakReference(handlerTarget), methodInfo));
		}

		private void RemoveEventHandler(string eventName, object? handlerTarget, MemberInfo methodInfo)
		{
			if (!_eventHandlers.TryGetValue(eventName, out List<Subscription>? subscriptions))
				return;

			for (int n = subscriptions.Count - 1; n >= 0; n--)
			{
				Subscription current = subscriptions[n];

				if (current.Subscriber != null && !current.Subscriber.IsAlive)
				{
					// If not alive, remove and continue
					subscriptions.RemoveAt(n);
					continue;
				}

				if (current.Subscriber?.Target == handlerTarget && current.Handler.Name == methodInfo.Name)
				{
					// Found the match, we can break
					subscriptions.RemoveAt(n);
					break;
				}
			}
		}

		private readonly struct Subscription : IEquatable<Subscription>
		{
			public Subscription(WeakReference? subscriber, MethodInfo handler)
			{
				Subscriber = subscriber;
				Handler = handler ?? throw new ArgumentNullException(nameof(handler));
			}

			public readonly WeakReference? Subscriber;
			public readonly MethodInfo Handler;

			public bool Equals(Subscription other) => Subscriber == other.Subscriber && Handler == other.Handler;

			public override bool Equals(object? obj) => obj is Subscription other && Equals(other);

			public override int GetHashCode() => Subscriber?.GetHashCode() ?? 0 ^ Handler.GetHashCode();
		}
	}
	
    public sealed class Command<T> : Command
	{
		public Command(Action<T?> execute)
			: base(o =>
			{
				if (IsValidParameter(o))
				{
					execute((T?)o);
				}
			})
		{
			if (execute == null)
			{
				throw new ArgumentNullException(nameof(execute));
			}
		}

		public Command(Action<T?> execute, Func<T?, bool> canExecute)
			: base(o =>
			{
				if (IsValidParameter(o))
				{
					execute.Invoke((T?)o);
				}
			}, o => IsValidParameter(o) && canExecute((T?)o))
		{
			if (execute == null)
				throw new ArgumentNullException(nameof(execute));
			if (canExecute == null)
				throw new ArgumentNullException(nameof(canExecute));
		}

		private static bool IsValidParameter(object? o)
		{
			if (o != null)
			{
				// The parameter isn't null, so we don't have to worry whether null is a valid option
				return o is T;
			}

			var t = typeof(T);

			// The parameter is null. Is T Nullable?
			if (Nullable.GetUnderlyingType(t) != null)
			{
				return true;
			}

			// Not a Nullable, if it's a value type then null is not valid
			return !t.IsValueType;
		}
	}

	public class Command : ICommand
	{
		private readonly Func<object?, bool>? _canExecute;
		private readonly Action<object?>? _execute;
		private readonly WeakEventManager? _weakEventManager = new WeakEventManager();

		public Command(Action<object?> execute)
		{
			_execute = execute ?? throw new ArgumentNullException(nameof(execute));
		}

		public Command(Action execute) : this(_ => execute())
		{
			if (execute == null)
				throw new ArgumentNullException(nameof(execute));
		}

		public Command(Action<object?> execute, Func<object?, bool> canExecute) : this(execute)
		{
			_canExecute = canExecute ?? throw new ArgumentNullException(nameof(canExecute));
		}

		public Command(Action execute, Func<bool> canExecute) : this(_ => execute(), _ => canExecute())
		{
            ArgumentNullException.ThrowIfNull(execute);
            ArgumentNullException.ThrowIfNull(canExecute);
        }

		public bool CanExecute(object? parameter)
		{
			return _canExecute == null || _canExecute(parameter);
		}

		public event EventHandler? CanExecuteChanged
		{
			add => _weakEventManager?.AddEventHandler(value);
			remove => _weakEventManager?.RemoveEventHandler(value);
		}

		public void Execute(object? parameter)
		{
			_execute?.Invoke(parameter);
		}

		public void ChangeCanExecute()
		{
			_weakEventManager?.HandleEvent(this, EventArgs.Empty, nameof(CanExecuteChanged));
		}
	}
}
