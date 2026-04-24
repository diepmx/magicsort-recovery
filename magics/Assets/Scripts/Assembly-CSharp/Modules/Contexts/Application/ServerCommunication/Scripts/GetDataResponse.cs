using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B76 RID: 2934
	public class GetDataResponse
	{
		// Token: 0x04003A73 RID: 14963
		[JsonProperty("data")]
		public JRaw Data;
	}
}
