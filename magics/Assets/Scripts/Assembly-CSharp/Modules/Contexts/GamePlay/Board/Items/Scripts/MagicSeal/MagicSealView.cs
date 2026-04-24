using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.MagicSeal
{
	// Token: 0x02000457 RID: 1111
	public class MagicSealView : AItemView
	{
		// Token: 0x06001D1F RID: 7455 RVA: 0x00009F36 File Offset: 0x00008136
		public override void Initialize()
		{
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00009F38 File Offset: 0x00008138
		public override void Spawn()
		{
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x00009F3A File Offset: 0x0000813A
		public void Prepare()
		{
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00009F3C File Offset: 0x0000813C
		public override void Recycle()
		{
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00009F3E File Offset: 0x0000813E
		public void PlayParticles()
		{
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00009F40 File Offset: 0x00008140
		public override void Show()
		{
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x00009F42 File Offset: 0x00008142
		public override void Hide()
		{
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x00009F44 File Offset: 0x00008144
		public void SetSorting(SealViewSorting sorting)
		{
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x00009F46 File Offset: 0x00008146
		private void SetSorting(Sorting front, Sorting top, Sorting bottom, bool isBottom)
		{
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x00009F48 File Offset: 0x00008148
		public void SetBackSorting(int i)
		{
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00028DB0 File Offset: 0x00026FB0
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00009F4A File Offset: 0x0000814A
		public void PlayUnLockAnimation(bool isBottomLocked)
		{
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00009F4C File Offset: 0x0000814C
		public void PlayLockAnimation()
		{
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x00009F4E File Offset: 0x0000814E
		public void PlayDisappearSFX()
		{
		}

		// Token: 0x04000FB3 RID: 4019
		[SerializeField]
		private GameObject _container;

		// Token: 0x04000FB4 RID: 4020
		[SerializeField]
		private GameObject _bottomLocker;

		// Token: 0x04000FB5 RID: 4021
		[SerializeField]
		private GameObject _backBottom;

		// Token: 0x04000FB6 RID: 4022
		[SerializeField]
		private GameObject _backOther;

		// Token: 0x04000FB7 RID: 4023
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04000FB8 RID: 4024
		[SerializeField]
		private Transform _snitchTarget;

		// Token: 0x04000FB9 RID: 4025
		[SerializeField]
		private SortingGroup _topSortingGroup;

		// Token: 0x04000FBA RID: 4026
		[SerializeField]
		private SortingGroup _belowSortingGroup;

		// Token: 0x04000FBB RID: 4027
		[SerializeField]
		private SortingGroup _frontSortingGroup;

		// Token: 0x04000FBC RID: 4028
		[SerializeField]
		private SortingGroup _bottomBackGroup;

		// Token: 0x04000FBD RID: 4029
		[SerializeField]
		private SortingGroup _lockerSortingGroup;

		// Token: 0x04000FBE RID: 4030
		[SerializeField]
		private Animation _animation;

		// Token: 0x04000FBF RID: 4031
		private const string DefaultAnimStateName = "Default";

		// Token: 0x04000FC0 RID: 4032
		private const string DisappearAnimStateName = "Disappear";

		// Token: 0x04000FC1 RID: 4033
		private const string UnLockAnimStateName = "Unlock";

		// Token: 0x04000FC2 RID: 4034
		private const string LockAnimStateName = "Lock";
	}
}
