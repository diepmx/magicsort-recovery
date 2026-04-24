using System;
using System.Runtime.CompilerServices;

namespace Modules.Infrastructure.Common.Scripts.SignalNS
{
	// Generic Signal class that carries a payload of type T
	// Used by all typed signals (OpenPopUpSignal, PlaySoundEffect, etc.)
	public class Signal<T> : BaseSignal
	{
		private event Action<T> _callback
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Subscribe(Action<T> handler)
		{
		}

		public void Unsubscribe(Action<T> handler)
		{
		}

		public void UnsubscribeAll()
		{
		}

		public void Invoke(T value)
		{
		}
	}

	// Generic Signal class with two type parameters
	// Used by signals like CurrencyRewardTargetActiveSignal : Signal<CurrencyType, CurrencyRewardTarget>
	public class Signal<T1, T2> : BaseSignal
	{
		private event Action<T1, T2> _callback
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Subscribe(Action<T1, T2> handler)
		{
		}

		public void Unsubscribe(Action<T1, T2> handler)
		{
		}

		public void UnsubscribeAll()
		{
		}

		public void Invoke(T1 value1, T2 value2)
		{
		}
	}
}
