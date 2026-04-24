using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B6A RID: 2922
	public class RemoteTimeResponse
	{
		// Token: 0x04003A57 RID: 14935
		[JsonProperty("current_time")]
		public long CurrentTime;
	}
}
