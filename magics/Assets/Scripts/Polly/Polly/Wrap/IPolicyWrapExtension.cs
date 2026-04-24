using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Polly.Wrap
{
	public static class IPolicyWrapExtension
	{
		[CompilerGenerated]
		private sealed class _003CGetPolicies_003Ed__0 : IEnumerable<IsPolicy>, IEnumerable, IEnumerator<IsPolicy>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private IsPolicy _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private IPolicyWrap policyWrap;

			public IPolicyWrap _003C_003E3__policyWrap;

			private IsPolicy[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private IEnumerator<IsPolicy> _003C_003E7__wrap3;

			IsPolicy IEnumerator<IsPolicy>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetPolicies_003Ed__0(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<IsPolicy> IEnumerable<IsPolicy>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[IteratorStateMachine(typeof(_003CGetPolicies_003Ed__0))]
		public static IEnumerable<IsPolicy> GetPolicies(this IPolicyWrap policyWrap)
		{
			return null;
		}

		public static IEnumerable<TPolicy> GetPolicies<TPolicy>(this IPolicyWrap policyWrap)
		{
			return null;
		}

		public static IEnumerable<TPolicy> GetPolicies<TPolicy>(this IPolicyWrap policyWrap, Func<TPolicy, bool> filter)
		{
			return null;
		}

		public static TPolicy GetPolicy<TPolicy>(this IPolicyWrap policyWrap)
		{
			return default(TPolicy);
		}

		public static TPolicy GetPolicy<TPolicy>(this IPolicyWrap policyWrap, Func<TPolicy, bool> filter)
		{
			return default(TPolicy);
		}
	}
}
