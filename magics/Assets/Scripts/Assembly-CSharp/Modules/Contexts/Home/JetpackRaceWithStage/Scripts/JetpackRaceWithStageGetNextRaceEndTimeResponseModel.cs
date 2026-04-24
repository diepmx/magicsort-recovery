using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000984 RID: 2436
	public class JetpackRaceWithStageGetNextRaceEndTimeResponseModel
	{
		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06005162 RID: 20834 RVA: 0x0001A943 File Offset: 0x00018B43
		// (set) Token: 0x06005163 RID: 20835 RVA: 0x0001A94B File Offset: 0x00018B4B
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06005164 RID: 20836 RVA: 0x0001A954 File Offset: 0x00018B54
		// (set) Token: 0x06005165 RID: 20837 RVA: 0x0001A95C File Offset: 0x00018B5C
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06005166 RID: 20838 RVA: 0x0001A965 File Offset: 0x00018B65
		// (set) Token: 0x06005167 RID: 20839 RVA: 0x0001A96D File Offset: 0x00018B6D
		[JsonProperty("maxReachableScore")]
		public int MaxReachableScore { get; set; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06005168 RID: 20840 RVA: 0x0001A976 File Offset: 0x00018B76
		// (set) Token: 0x06005169 RID: 20841 RVA: 0x0001A97E File Offset: 0x00018B7E
		[JsonProperty("stage")]
		public int CurrentStage { get; set; }
	}
}
