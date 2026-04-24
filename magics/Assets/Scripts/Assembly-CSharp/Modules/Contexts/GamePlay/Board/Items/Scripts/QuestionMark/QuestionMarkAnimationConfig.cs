using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.QuestionMark
{
	// Token: 0x02000451 RID: 1105
	[CreateAssetMenu(fileName = "QuestionMarkAnimationConfig", menuName = "Configs/QuestionMarkAnimationConfig")]
	public class QuestionMarkAnimationConfig : ScriptableObject
	{
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x00009E53 File Offset: 0x00008053
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x00009E5B File Offset: 0x0000805B
		public float SnitchStickerScaleDuration { get; private set; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x00009E64 File Offset: 0x00008064
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x00009E6C File Offset: 0x0000806C
		public float SnitchStickerStartScale { get; private set; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x00009E75 File Offset: 0x00008075
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x00009E7D File Offset: 0x0000807D
		public float SnitchStickerTargetScale { get; private set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x00009E86 File Offset: 0x00008086
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x00009E8E File Offset: 0x0000808E
		public AnimationCurve SnitchStickerScaleCurve { get; private set; }
	}
}
