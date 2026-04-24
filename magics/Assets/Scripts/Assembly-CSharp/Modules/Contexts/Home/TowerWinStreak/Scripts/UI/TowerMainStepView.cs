using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Chest.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000505 RID: 1285
	public class TowerMainStepView : MonoBehaviour, ITowerStepView, IDisposable
	{
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060025DD RID: 9693 RVA: 0x0000CCAE File Offset: 0x0000AEAE
		// (set) Token: 0x060025DE RID: 9694 RVA: 0x0000CCB6 File Offset: 0x0000AEB6
		public bool IsUnlocked { get; set; }

		// Token: 0x060025DF RID: 9695 RVA: 0x0000CCBF File Offset: 0x0000AEBF
		public void Initialize(TowerWinStreakStepViewModel viewModel)
		{
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x0000CCC1 File Offset: 0x0000AEC1
		public void Unlock()
		{
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x0000CCC3 File Offset: 0x0000AEC3
		public Tween UnlockWithAnimation()
		{
			return null;
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x0000CCC6 File Offset: 0x0000AEC6
		public void Lock()
		{
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x00029274 File Offset: 0x00027474
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0002928C File Offset: 0x0002748C
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0000CCCA File Offset: 0x0000AECA
		public Sequence RevealRewards()
		{
			return null;
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0000CCCD File Offset: 0x0000AECD
		public void OpenToolbar()
		{
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0000CCCF File Offset: 0x0000AECF
		public void Dispose()
		{
		}

		// Token: 0x04001443 RID: 5187
		[SerializeField]
		private TextMeshPro _stepText;

		// Token: 0x04001444 RID: 5188
		[SerializeField]
		private ParticleSystem _unlockParticle;

		// Token: 0x04001445 RID: 5189
		[SerializeField]
		private SpriteRenderer _mainStepIcon;

		// Token: 0x04001446 RID: 5190
		[SerializeField]
		public ChestView _chestView;

		// Token: 0x04001447 RID: 5191
		[SerializeField]
		private TowerAnimationsConfig _animationsConfig;

		// Token: 0x04001448 RID: 5192
		private Sequence _unlockSequence;
	}
}
