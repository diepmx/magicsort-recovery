using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B4E RID: 2894
	public class PutFileRequestModel
	{
		// Token: 0x04003991 RID: 14737
		[JsonProperty("file_name")]
		public string FileName;

		// Token: 0x04003992 RID: 14738
		[JsonProperty("data")]
		public JRaw Data;
	}
}
