using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000687 RID: 1671
	[CreateAssetMenu(fileName = "SkyJumpWithStageAreYouSureAnimationConfig", menuName = "Configs/SkyJumpWithStageAreYouSureAnimationConfig")]
	public class SkyJumpWithStageAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x0600331C RID: 13084 RVA: 0x00010F95 File Offset: 0x0000F195
		// (set) Token: 0x0600331D RID: 13085 RVA: 0x00010F9D File Offset: 0x0000F19D
		public float AnimationStartDelay { get; private set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600331E RID: 13086 RVA: 0x00010FA6 File Offset: 0x0000F1A6
		// (set) Token: 0x0600331F RID: 13087 RVA: 0x00010FAE File Offset: 0x0000F1AE
		public float PillowFallTime { get; private set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06003320 RID: 13088 RVA: 0x00010FB7 File Offset: 0x0000F1B7
		// (set) Token: 0x06003321 RID: 13089 RVA: 0x00010FBF File Offset: 0x0000F1BF
		public float JumpFallYPosition { get; private set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06003322 RID: 13090 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		// (set) Token: 0x06003323 RID: 13091 RVA: 0x00010FD0 File Offset: 0x0000F1D0
		public float JumpFallXPosition { get; private set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06003324 RID: 13092 RVA: 0x00010FD9 File Offset: 0x0000F1D9
		// (set) Token: 0x06003325 RID: 13093 RVA: 0x00010FE1 File Offset: 0x0000F1E1
		public float JumpScalePrepDuration { get; private set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06003326 RID: 13094 RVA: 0x00010FEA File Offset: 0x0000F1EA
		// (set) Token: 0x06003327 RID: 13095 RVA: 0x00010FF2 File Offset: 0x0000F1F2
		public Vector3 JumpScalePrep { get; private set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06003328 RID: 13096 RVA: 0x00010FFB File Offset: 0x0000F1FB
		// (set) Token: 0x06003329 RID: 13097 RVA: 0x00011003 File Offset: 0x0000F203
		public AnimationCurve JumpScalePrepAnimationCurve { get; private set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x0600332A RID: 13098 RVA: 0x0001100C File Offset: 0x0000F20C
		// (set) Token: 0x0600332B RID: 13099 RVA: 0x00011014 File Offset: 0x0000F214
		public float UserJumpDelay { get; private set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x0001101D File Offset: 0x0000F21D
		// (set) Token: 0x0600332D RID: 13101 RVA: 0x00011025 File Offset: 0x0000F225
		public float PillowJumpScalePrepDuration { get; private set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x0001102E File Offset: 0x0000F22E
		// (set) Token: 0x0600332F RID: 13103 RVA: 0x00011036 File Offset: 0x0000F236
		public Vector3 PillowJumpScalePrep { get; private set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003330 RID: 13104 RVA: 0x0001103F File Offset: 0x0000F23F
		// (set) Token: 0x06003331 RID: 13105 RVA: 0x00011047 File Offset: 0x0000F247
		public AnimationCurve PillowJumpScalePrepAnimationCurve { get; private set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003332 RID: 13106 RVA: 0x00011050 File Offset: 0x0000F250
		// (set) Token: 0x06003333 RID: 13107 RVA: 0x00011058 File Offset: 0x0000F258
		public float JumpPower { get; private set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06003334 RID: 13108 RVA: 0x00011061 File Offset: 0x0000F261
		// (set) Token: 0x06003335 RID: 13109 RVA: 0x00011069 File Offset: 0x0000F269
		public float PillowFallDuration { get; private set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06003336 RID: 13110 RVA: 0x00011072 File Offset: 0x0000F272
		// (set) Token: 0x06003337 RID: 13111 RVA: 0x0001107A File Offset: 0x0000F27A
		public AnimationCurve PillowFallCurve { get; private set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06003338 RID: 13112 RVA: 0x00011083 File Offset: 0x0000F283
		// (set) Token: 0x06003339 RID: 13113 RVA: 0x0001108B File Offset: 0x0000F28B
		public float PillowFallYPosition { get; private set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x0600333A RID: 13114 RVA: 0x00011094 File Offset: 0x0000F294
		// (set) Token: 0x0600333B RID: 13115 RVA: 0x0001109C File Offset: 0x0000F29C
		public float JumpFallDuration { get; private set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x000110A5 File Offset: 0x0000F2A5
		// (set) Token: 0x0600333D RID: 13117 RVA: 0x000110AD File Offset: 0x0000F2AD
		public float MidAirRotationDuration { get; private set; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x000110B6 File Offset: 0x0000F2B6
		// (set) Token: 0x0600333F RID: 13119 RVA: 0x000110BE File Offset: 0x0000F2BE
		public float RestartDelayTime { get; private set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x000110C7 File Offset: 0x0000F2C7
		// (set) Token: 0x06003341 RID: 13121 RVA: 0x000110CF File Offset: 0x0000F2CF
		public AnimationCurve MidAirRotationEase { get; private set; }
	}
}
