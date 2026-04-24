using System;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B36 RID: 2870
	[CreateAssetMenu(fileName = "DailySpriteConfig", menuName = "Configs/DailySpriteConfig")]
	public class DailySpriteConfig : ScriptableObject
	{
		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06006315 RID: 25365 RVA: 0x00020467 File Offset: 0x0001E667
		// (set) Token: 0x06006316 RID: 25366 RVA: 0x0002046F File Offset: 0x0001E66F
		public Sprite DailyClaimedSprite { get; private set; }

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06006317 RID: 25367 RVA: 0x00020478 File Offset: 0x0001E678
		// (set) Token: 0x06006318 RID: 25368 RVA: 0x00020480 File Offset: 0x0001E680
		public Sprite DailyUnlockedSelectedSprite { get; private set; }

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06006319 RID: 25369 RVA: 0x00020489 File Offset: 0x0001E689
		// (set) Token: 0x0600631A RID: 25370 RVA: 0x00020491 File Offset: 0x0001E691
		public Sprite DailyUnclaimedSprite { get; private set; }

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x0600631B RID: 25371 RVA: 0x0002049A File Offset: 0x0001E69A
		// (set) Token: 0x0600631C RID: 25372 RVA: 0x000204A2 File Offset: 0x0001E6A2
		public Sprite DailyUpcomingSprite { get; private set; }

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x0600631D RID: 25373 RVA: 0x000204AB File Offset: 0x0001E6AB
		// (set) Token: 0x0600631E RID: 25374 RVA: 0x000204B3 File Offset: 0x0001E6B3
		public Sprite DailyLockedSelectedSprite { get; private set; }

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x0600631F RID: 25375 RVA: 0x000204BC File Offset: 0x0001E6BC
		// (set) Token: 0x06006320 RID: 25376 RVA: 0x000204C4 File Offset: 0x0001E6C4
		public Sprite DailyPurpleSeparator { get; private set; }

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06006321 RID: 25377 RVA: 0x000204CD File Offset: 0x0001E6CD
		// (set) Token: 0x06006322 RID: 25378 RVA: 0x000204D5 File Offset: 0x0001E6D5
		public Sprite DailyGreenSeperator { get; private set; }
	}
}
