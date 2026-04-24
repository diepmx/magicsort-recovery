using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B74 RID: 2932
	public class SyncResponse
	{
		// Token: 0x04003A70 RID: 14960
		[JsonProperty("isSuccessful")]
		public bool IsSuccessful;
	}
}
