using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x0200071C RID: 1820
	[CreateAssetMenu(fileName = "RevealAnimationConfig", menuName = "Configs/RevealAnimationConfig")]
	public class RevealAnimationConfig : ScriptableObject
	{
		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06003936 RID: 14646 RVA: 0x00012F0C File Offset: 0x0001110C
		// (set) Token: 0x06003937 RID: 14647 RVA: 0x00012F14 File Offset: 0x00011114
		public float DelayBetweenReveals { get; set; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06003938 RID: 14648 RVA: 0x00012F1D File Offset: 0x0001111D
		// (set) Token: 0x06003939 RID: 14649 RVA: 0x00012F25 File Offset: 0x00011125
		public Vector3 PivotOffset { get; set; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x0600393A RID: 14650 RVA: 0x00012F2E File Offset: 0x0001112E
		// (set) Token: 0x0600393B RID: 14651 RVA: 0x00012F36 File Offset: 0x00011136
		public float RevealAnimationChestOffset { get; set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x00012F3F File Offset: 0x0001113F
		// (set) Token: 0x0600393D RID: 14653 RVA: 0x00012F47 File Offset: 0x00011147
		public float HorizontalOffset { get; set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x0600393E RID: 14654 RVA: 0x00012F50 File Offset: 0x00011150
		// (set) Token: 0x0600393F RID: 14655 RVA: 0x00012F58 File Offset: 0x00011158
		public float VerticalOffset { get; set; }
	}
}
