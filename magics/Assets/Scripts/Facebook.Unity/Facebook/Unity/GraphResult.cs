using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Facebook.Unity
{
	internal class GraphResult : ResultBase, IGraphResult, IResult
	{
		public IList<object> ResultList { get; private set; }

		public Texture2D Texture { get; private set; }

		internal GraphResult(UnityWebRequestAsyncOperation result)
			: base(null)
		{
		}

		private void Init(string rawResult)
		{
		}
	}
}
