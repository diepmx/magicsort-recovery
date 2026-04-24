using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000921 RID: 2337
	[Serializable]
	public class MagicLabRemoteTaskModel
	{
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06004DF1 RID: 19953 RVA: 0x000197C5 File Offset: 0x000179C5
		// (set) Token: 0x06004DF2 RID: 19954 RVA: 0x000197CD File Offset: 0x000179CD
		[JsonProperty("taskType")]
		public MagicLabTaskType MagicLabTaskType { get; set; }

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06004DF3 RID: 19955 RVA: 0x000197D6 File Offset: 0x000179D6
		// (set) Token: 0x06004DF4 RID: 19956 RVA: 0x000197DE File Offset: 0x000179DE
		[JsonProperty("amount")]
		public int RequiredAmount { get; set; }
	}
}
