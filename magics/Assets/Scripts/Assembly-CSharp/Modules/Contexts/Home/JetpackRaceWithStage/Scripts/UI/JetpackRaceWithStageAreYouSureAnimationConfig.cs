using System;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200098E RID: 2446
	[CreateAssetMenu(fileName = "JetpackRaceWithStageAreYouSureAnimationConfig", menuName = "Configs/JetpackRaceWithStageAreYouSureAnimationConfig", order = 1)]
	public class JetpackRaceWithStageAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06005213 RID: 21011 RVA: 0x0001ACA7 File Offset: 0x00018EA7
		// (set) Token: 0x06005214 RID: 21012 RVA: 0x0001ACAF File Offset: 0x00018EAF
		public float AnimatorStartTime { get; private set; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06005215 RID: 21013 RVA: 0x0001ACB8 File Offset: 0x00018EB8
		// (set) Token: 0x06005216 RID: 21014 RVA: 0x0001ACC0 File Offset: 0x00018EC0
		public float LoopStartInterval { get; private set; }

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x0001ACC9 File Offset: 0x00018EC9
		// (set) Token: 0x06005218 RID: 21016 RVA: 0x0001ACD1 File Offset: 0x00018ED1
		public float ContinuousParticleTime { get; private set; }
	}
}
