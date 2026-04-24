using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000504 RID: 1284
	public class TowerIntermediateStepView : MonoBehaviour, ITowerStepView, IDisposable
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x0000CC89 File Offset: 0x0000AE89
		// (set) Token: 0x060025D3 RID: 9683 RVA: 0x0000CC91 File Offset: 0x0000AE91
		public bool IsUnlocked { get; set; }

		// Token: 0x060025D4 RID: 9684 RVA: 0x0000CC9A File Offset: 0x0000AE9A
		public void Unlock()
		{
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		public void Lock()
		{
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x0000CC9E File Offset: 0x0000AE9E
		public void Initialize(TowerWinStreakStepViewModel viewModel)
		{
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		public void SetIntermediateStepImage(bool isClaimed)
		{
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0000CCA2 File Offset: 0x0000AEA2
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x00029244 File Offset: 0x00027444
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0002925C File Offset: 0x0002745C
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		public void Dispose()
		{
		}

		// Token: 0x04001440 RID: 5184
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04001441 RID: 5185
		[SerializeField]
		private TowerAnimationsConfig _towerAnimationsConfig;
	}
}
