using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Blob
{
	// Token: 0x020003C8 RID: 968
	[CreateAssetMenu(fileName = "HomeUiAnimationConfig", menuName = "Configs/HomeUiAnimationConfig")]
	public class HomeUiAnimationConfig : ScriptableObject
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0000799A File Offset: 0x00005B9A
		// (set) Token: 0x060015B8 RID: 5560 RVA: 0x000079A2 File Offset: 0x00005BA2
		public float HideButtonScaleDuration { get; private set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x000079AB File Offset: 0x00005BAB
		// (set) Token: 0x060015BA RID: 5562 RVA: 0x000079B3 File Offset: 0x00005BB3
		public float HideCardScaleDuration { get; private set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x000079BC File Offset: 0x00005BBC
		// (set) Token: 0x060015BC RID: 5564 RVA: 0x000079C4 File Offset: 0x00005BC4
		public AnimationCurve HideCardScaleCurve { get; private set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x000079CD File Offset: 0x00005BCD
		// (set) Token: 0x060015BE RID: 5566 RVA: 0x000079D5 File Offset: 0x00005BD5
		public AnimationCurve HideCardMoveCurve { get; private set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x000079DE File Offset: 0x00005BDE
		// (set) Token: 0x060015C0 RID: 5568 RVA: 0x000079E6 File Offset: 0x00005BE6
		public float HidePosterScaleTime { get; private set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x000079EF File Offset: 0x00005BEF
		// (set) Token: 0x060015C2 RID: 5570 RVA: 0x000079F7 File Offset: 0x00005BF7
		public float HidePosterScaleDuration { get; private set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x00007A00 File Offset: 0x00005C00
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x00007A08 File Offset: 0x00005C08
		public AnimationCurve HidePosterScaleCurve { get; private set; }
	}
}
