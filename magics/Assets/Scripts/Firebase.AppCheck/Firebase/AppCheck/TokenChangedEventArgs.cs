using System;

namespace Firebase.AppCheck
{
	public sealed class TokenChangedEventArgs : EventArgs
	{
		public AppCheckToken Token { get; set; }
	}
}
