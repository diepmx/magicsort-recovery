using System;
using Modules.Contexts.Home.UI.Chest.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B1A RID: 2842
	public class InLevelBroomStreakView : MonoBehaviour
	{
		// Token: 0x060061EC RID: 25068 RVA: 0x0001FF31 File Offset: 0x0001E131
		public void Show()
		{
		}

		// Token: 0x060061ED RID: 25069 RVA: 0x0001FF33 File Offset: 0x0001E133
		public void Hide()
		{
		}

		// Token: 0x04003888 RID: 14472
		[SerializeField]
		private TextMeshPro _streakText;

		// Token: 0x04003889 RID: 14473
		[SerializeField]
		private SpriteRenderer _chestSpriteRenderer;

		// Token: 0x0400388A RID: 14474
		[SerializeField]
		private ChestSpriteConfig _config;

		// Token: 0x0400388B RID: 14475
		private BroomStreakService _service;
	}
}
