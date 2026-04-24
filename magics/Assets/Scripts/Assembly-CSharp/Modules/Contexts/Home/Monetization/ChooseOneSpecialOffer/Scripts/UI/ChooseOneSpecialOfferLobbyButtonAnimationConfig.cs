using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x0200082C RID: 2092
	[CreateAssetMenu(fileName = "ChooseOneSpecialOfferLobbyButtonAnimationConfig", menuName = "Configs/ChooseOneSpecialOfferLobbyButtonAnimationConfig")]
	public class ChooseOneSpecialOfferLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x00016264 File Offset: 0x00014464
		// (set) Token: 0x06004335 RID: 17205 RVA: 0x0001626C File Offset: 0x0001446C
		public float SaleTextJumpDuration { get; private set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06004336 RID: 17206 RVA: 0x00016275 File Offset: 0x00014475
		// (set) Token: 0x06004337 RID: 17207 RVA: 0x0001627D File Offset: 0x0001447D
		public AnimationCurve SaleTextSampleYPosition { get; private set; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06004338 RID: 17208 RVA: 0x00016286 File Offset: 0x00014486
		// (set) Token: 0x06004339 RID: 17209 RVA: 0x0001628E File Offset: 0x0001448E
		public AnimationCurve SaleTextSampleZRotation { get; private set; }

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x00016297 File Offset: 0x00014497
		// (set) Token: 0x0600433B RID: 17211 RVA: 0x0001629F File Offset: 0x0001449F
		public AnimationCurve SaleTextFirstPivotZRotation { get; private set; }

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x000162A8 File Offset: 0x000144A8
		// (set) Token: 0x0600433D RID: 17213 RVA: 0x000162B0 File Offset: 0x000144B0
		public AnimationCurve SaleTextSecondPivotZRotation { get; private set; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x000162B9 File Offset: 0x000144B9
		// (set) Token: 0x0600433F RID: 17215 RVA: 0x000162C1 File Offset: 0x000144C1
		public float FirstPivotRotationDuration { get; private set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06004340 RID: 17216 RVA: 0x000162CA File Offset: 0x000144CA
		// (set) Token: 0x06004341 RID: 17217 RVA: 0x000162D2 File Offset: 0x000144D2
		public float SecondPivotRotationDuration { get; private set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x000162DB File Offset: 0x000144DB
		// (set) Token: 0x06004343 RID: 17219 RVA: 0x000162E3 File Offset: 0x000144E3
		public float FirstPivotRotationMultiplier { get; private set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x000162EC File Offset: 0x000144EC
		// (set) Token: 0x06004345 RID: 17221 RVA: 0x000162F4 File Offset: 0x000144F4
		public float SecondPivotRotationMultiplier { get; private set; }

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06004346 RID: 17222 RVA: 0x000162FD File Offset: 0x000144FD
		// (set) Token: 0x06004347 RID: 17223 RVA: 0x00016305 File Offset: 0x00014505
		public float MainLoopIntervalDuration { get; private set; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06004348 RID: 17224 RVA: 0x0001630E File Offset: 0x0001450E
		// (set) Token: 0x06004349 RID: 17225 RVA: 0x00016316 File Offset: 0x00014516
		public Vector2 RandomStartDelayMinMax { get; private set; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x0600434A RID: 17226 RVA: 0x0001631F File Offset: 0x0001451F
		// (set) Token: 0x0600434B RID: 17227 RVA: 0x00016327 File Offset: 0x00014527
		public float IconScaleDuration { get; private set; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x0600434C RID: 17228 RVA: 0x00016330 File Offset: 0x00014530
		// (set) Token: 0x0600434D RID: 17229 RVA: 0x00016338 File Offset: 0x00014538
		public AnimationCurve IconScaleCurve { get; private set; }
	}
}
