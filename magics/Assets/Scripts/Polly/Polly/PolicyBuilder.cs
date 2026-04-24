using System;
using System.ComponentModel;

namespace Polly
{
	public sealed class PolicyBuilder
	{
		internal ExceptionPredicates ExceptionPredicates { get; }

		internal PolicyBuilder(ExceptionPredicate exceptionPredicate)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return false;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return 0;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return null;
		}

		public PolicyBuilder Or<TException>() where TException : Exception
		{
			return null;
		}

		public PolicyBuilder Or<TException>(Func<TException, bool> exceptionPredicate) where TException : Exception
		{
			return null;
		}

		public PolicyBuilder OrInner<TException>() where TException : Exception
		{
			return null;
		}

		public PolicyBuilder OrInner<TException>(Func<TException, bool> exceptionPredicate) where TException : Exception
		{
			return null;
		}

		internal static ExceptionPredicate HandleInner(Func<Exception, bool> predicate)
		{
			return null;
		}

		private static Exception HandleInnerNested(Func<Exception, bool> predicate, Exception current)
		{
			return null;
		}

		public PolicyBuilder<TResult> OrResult<TResult>(Func<TResult, bool> resultPredicate)
		{
			return null;
		}

		public PolicyBuilder<TResult> OrResult<TResult>(TResult result)
		{
			return null;
		}
	}
	public sealed class PolicyBuilder<TResult>
	{
		internal ExceptionPredicates ExceptionPredicates { get; }

		internal ResultPredicates<TResult> ResultPredicates { get; }

		private PolicyBuilder()
		{
		}

		internal PolicyBuilder(Func<TResult, bool> resultPredicate)
		{
		}

		internal PolicyBuilder(ExceptionPredicate predicate)
		{
		}

		internal PolicyBuilder(ExceptionPredicates exceptionPredicates)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return null;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return false;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return 0;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return null;
		}

		public PolicyBuilder<TResult> OrResult(Func<TResult, bool> resultPredicate)
		{
			return null;
		}

		public PolicyBuilder<TResult> OrResult(TResult result)
		{
			return null;
		}

		public PolicyBuilder<TResult> Or<TException>() where TException : Exception
		{
			return null;
		}

		public PolicyBuilder<TResult> Or<TException>(Func<TException, bool> exceptionPredicate) where TException : Exception
		{
			return null;
		}

		public PolicyBuilder<TResult> OrInner<TException>() where TException : Exception
		{
			return null;
		}

		public PolicyBuilder<TResult> OrInner<TException>(Func<TException, bool> exceptionPredicate) where TException : Exception
		{
			return null;
		}
	}
}
