using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x02000717 RID: 1815
	[CreateAssetMenu(fileName = "ChestAnimationsConfig", menuName = "Configs/ChestAnimationsConfig")]
	public class ChestAnimationsConfig : ScriptableObject
	{
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06003909 RID: 14601 RVA: 0x00012E02 File Offset: 0x00011002
		// (set) Token: 0x0600390A RID: 14602 RVA: 0x00012E0A File Offset: 0x0001100A
		public float DelayBetweenReveals { get; set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x0600390B RID: 14603 RVA: 0x00012E13 File Offset: 0x00011013
		// (set) Token: 0x0600390C RID: 14604 RVA: 0x00012E1B File Offset: 0x0001101B
		public Vector3 PivotOffset { get; set; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x00012E24 File Offset: 0x00011024
		// (set) Token: 0x0600390E RID: 14606 RVA: 0x00012E2C File Offset: 0x0001102C
		public float RevealAnimationChestOffset { get; set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x00012E35 File Offset: 0x00011035
		// (set) Token: 0x06003910 RID: 14608 RVA: 0x00012E3D File Offset: 0x0001103D
		public float HorizontalOffset { get; set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06003911 RID: 14609 RVA: 0x00012E46 File Offset: 0x00011046
		// (set) Token: 0x06003912 RID: 14610 RVA: 0x00012E4E File Offset: 0x0001104E
		public int VerticalOffset { get; set; }
	}
}
