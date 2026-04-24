using System;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000991 RID: 2449
	[CreateAssetMenu(fileName = "JetpackRaceWithStageBannerAnimationConfig", menuName = "Configs/JetpackRaceWithStageBannerAnimationConfig")]
	public class JetpackRaceWithStageBannerAnimationConfig : ScriptableObject
	{
		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06005226 RID: 21030 RVA: 0x0001AD08 File Offset: 0x00018F08
		// (set) Token: 0x06005227 RID: 21031 RVA: 0x0001AD10 File Offset: 0x00018F10
		public Vector3 ScaleInTarget { get; private set; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x0001AD19 File Offset: 0x00018F19
		// (set) Token: 0x06005229 RID: 21033 RVA: 0x0001AD21 File Offset: 0x00018F21
		public float ScaleInDuration { get; private set; }

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x0600522A RID: 21034 RVA: 0x0001AD2A File Offset: 0x00018F2A
		// (set) Token: 0x0600522B RID: 21035 RVA: 0x0001AD32 File Offset: 0x00018F32
		public AnimationCurve ScaleInCurve { get; private set; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600522C RID: 21036 RVA: 0x0001AD3B File Offset: 0x00018F3B
		// (set) Token: 0x0600522D RID: 21037 RVA: 0x0001AD43 File Offset: 0x00018F43
		public float ScaleOutDuration { get; private set; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x0600522E RID: 21038 RVA: 0x0001AD4C File Offset: 0x00018F4C
		// (set) Token: 0x0600522F RID: 21039 RVA: 0x0001AD54 File Offset: 0x00018F54
		public AnimationCurve ScaleOutCurve { get; private set; }

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06005230 RID: 21040 RVA: 0x0001AD5D File Offset: 0x00018F5D
		// (set) Token: 0x06005231 RID: 21041 RVA: 0x0001AD65 File Offset: 0x00018F65
		public float UserViewMoveDuration { get; private set; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06005232 RID: 21042 RVA: 0x0001AD6E File Offset: 0x00018F6E
		// (set) Token: 0x06005233 RID: 21043 RVA: 0x0001AD76 File Offset: 0x00018F76
		public AnimationCurve UserViewMoveCurve { get; private set; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06005234 RID: 21044 RVA: 0x0001AD7F File Offset: 0x00018F7F
		// (set) Token: 0x06005235 RID: 21045 RVA: 0x0001AD87 File Offset: 0x00018F87
		public float OpponentViewMoveDuration { get; private set; }

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06005236 RID: 21046 RVA: 0x0001AD90 File Offset: 0x00018F90
		// (set) Token: 0x06005237 RID: 21047 RVA: 0x0001AD98 File Offset: 0x00018F98
		public AnimationCurve OpponentViewMoveCurve { get; private set; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06005238 RID: 21048 RVA: 0x0001ADA1 File Offset: 0x00018FA1
		// (set) Token: 0x06005239 RID: 21049 RVA: 0x0001ADA9 File Offset: 0x00018FA9
		public float ParticleTime { get; private set; }

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x0001ADB2 File Offset: 0x00018FB2
		// (set) Token: 0x0600523B RID: 21051 RVA: 0x0001ADBA File Offset: 0x00018FBA
		public Vector3 ParticleOffset { get; private set; }

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x0600523C RID: 21052 RVA: 0x0001ADC3 File Offset: 0x00018FC3
		// (set) Token: 0x0600523D RID: 21053 RVA: 0x0001ADCB File Offset: 0x00018FCB
		public float UserRankScaleDuration { get; private set; }

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x0600523E RID: 21054 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		// (set) Token: 0x0600523F RID: 21055 RVA: 0x0001ADDC File Offset: 0x00018FDC
		public AnimationCurve UserRankScaleInCurve { get; private set; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06005240 RID: 21056 RVA: 0x0001ADE5 File Offset: 0x00018FE5
		// (set) Token: 0x06005241 RID: 21057 RVA: 0x0001ADED File Offset: 0x00018FED
		public AnimationCurve UserRankScaleOutCurve { get; private set; }

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06005242 RID: 21058 RVA: 0x0001ADF6 File Offset: 0x00018FF6
		// (set) Token: 0x06005243 RID: 21059 RVA: 0x0001ADFE File Offset: 0x00018FFE
		public float AnimationDelay { get; private set; }
	}
}
