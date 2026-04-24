using System;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B1 RID: 1201
	[CreateAssetMenu(fileName = "WheelOfFortunePopUpConfig", menuName = "Configs/WheelOfFortunePopUpConfig")]
	public class WheelOfFortunePopUpConfig : ScriptableObject
	{
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x0000BA2F File Offset: 0x00009C2F
		// (set) Token: 0x0600223E RID: 8766 RVA: 0x0000BA37 File Offset: 0x00009C37
		public float ProgressBarWidth { get; private set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x0000BA40 File Offset: 0x00009C40
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x0000BA48 File Offset: 0x00009C48
		public Sprite ProgressBarFilledSprite { get; private set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x0000BA51 File Offset: 0x00009C51
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x0000BA59 File Offset: 0x00009C59
		public Sprite ProgressBarNotFilledSprite { get; private set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0000BA62 File Offset: 0x00009C62
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x0000BA6A File Offset: 0x00009C6A
		public float FirstStageFullWidth { get; private set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x0000BA73 File Offset: 0x00009C73
		// (set) Token: 0x06002246 RID: 8774 RVA: 0x0000BA7B File Offset: 0x00009C7B
		public float SecondStageFullWidth { get; private set; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x0000BA84 File Offset: 0x00009C84
		// (set) Token: 0x06002248 RID: 8776 RVA: 0x0000BA8C File Offset: 0x00009C8C
		public float ThirdStageFullWidth { get; private set; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x0000BA95 File Offset: 0x00009C95
		// (set) Token: 0x0600224A RID: 8778 RVA: 0x0000BA9D File Offset: 0x00009C9D
		public float FourthStageFullWidth { get; private set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x0000BAA6 File Offset: 0x00009CA6
		// (set) Token: 0x0600224C RID: 8780 RVA: 0x0000BAAE File Offset: 0x00009CAE
		public float FifthStageFullWidth { get; private set; }

		// Token: 0x0600224D RID: 8781 RVA: 0x0000BAB7 File Offset: 0x00009CB7
		public float GetStageFullWidth(int stage)
		{
			return 0f;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0000BABE File Offset: 0x00009CBE
		public float GetPreviousStageFullWidth(int stage)
		{
			return 0f;
		}
	}
}
