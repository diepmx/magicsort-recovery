using UnityEngine;
using UnityEngine.Scripting;

namespace SimpleFileBrowser
{
	public class FBPermissionCallbackAndroid : AndroidJavaProxy
	{
		private object threadLock;

		public int Result { get; private set; }

		public FBPermissionCallbackAndroid(object threadLock)
			: base((string)null)
		{
		}

		[Preserve]
		public void OnPermissionResult(int result)
		{
		}
	}
}
