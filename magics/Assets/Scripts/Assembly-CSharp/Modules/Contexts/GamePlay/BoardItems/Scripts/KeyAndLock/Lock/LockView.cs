using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock
{
	// Token: 0x020003E5 RID: 997
	public class LockView : AItemView
	{
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00007F1A File Offset: 0x0000611A
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x00007F22 File Offset: 0x00006122
		public LockAnimationView LockAnimationView { get; private set; }

		// Token: 0x060016DD RID: 5853 RVA: 0x00007F2B File Offset: 0x0000612B
		public override void Initialize()
		{
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00007F2D File Offset: 0x0000612D
		public override void Spawn()
		{
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00007F2F File Offset: 0x0000612F
		public override void Recycle()
		{
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x00007F31 File Offset: 0x00006131
		public void Prepare(KeyLockType keyLockType, bool isDouble, int bottleHeight, float localPositionX)
		{
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00007F33 File Offset: 0x00006133
		private void SetType(KeyLockType keyLockType, bool isDouble, int bottleHeight)
		{
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00007F35 File Offset: 0x00006135
		public void PlayUnlockAnimation(float delay)
		{
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00007F37 File Offset: 0x00006137
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00007F39 File Offset: 0x00006139
		private void Unlock()
		{
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00007F3B File Offset: 0x0000613B
		private void PlayUnlockParticle()
		{
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00007F3D File Offset: 0x0000613D
		public override void Show()
		{
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00007F3F File Offset: 0x0000613F
		public override void Hide()
		{
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000288C4 File Offset: 0x00026AC4
		public Vector3 GetTargetPositionForKey(int height)
		{
			return default(Vector3);
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00007F41 File Offset: 0x00006141
		private void DeactivateAllViews()
		{
		}

		// Token: 0x04000C5F RID: 3167
		[SerializeField]
		private LockAnimationView _4SoloLockAnimationView;

		// Token: 0x04000C60 RID: 3168
		[SerializeField]
		private LockAnimationView _4DoubleLockAnimationView;

		// Token: 0x04000C61 RID: 3169
		[SerializeField]
		private LockAnimationView _5SoloLockAnimationView;

		// Token: 0x04000C62 RID: 3170
		[SerializeField]
		private LockAnimationView _5DoubleLockAnimationView;

		// Token: 0x04000C63 RID: 3171
		[SerializeField]
		private LockViewConfig _lockViewConfig;

		// Token: 0x04000C64 RID: 3172
		[SerializeField]
		private Transform _lockTargetTransformForKey;

		// Token: 0x04000C65 RID: 3173
		[SerializeField]
		private Transform _5lockTargetTransformForKey;

		// Token: 0x04000C66 RID: 3174
		[SerializeField]
		private ParticleSystem _unlockParticle;

		// Token: 0x04000C67 RID: 3175
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000C69 RID: 3177
		private Sequence _mainSequence;
	}
}
