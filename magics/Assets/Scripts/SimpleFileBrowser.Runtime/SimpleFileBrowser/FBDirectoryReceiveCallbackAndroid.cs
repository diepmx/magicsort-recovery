using UnityEngine;
using UnityEngine.Scripting;

namespace SimpleFileBrowser
{
	public class FBDirectoryReceiveCallbackAndroid : AndroidJavaProxy
	{
		private readonly FileBrowser.AndroidSAFDirectoryPickCallback callback;

		private readonly FBCallbackHelper callbackHelper;

		public FBDirectoryReceiveCallbackAndroid(FileBrowser.AndroidSAFDirectoryPickCallback callback)
			: base((string)null)
		{
		}

		[Preserve]
		public void OnDirectoryPicked(string rawUri, string name)
		{
		}

		private void DirectoryPickedCallback(string rawUri, string name)
		{
		}
	}
}
