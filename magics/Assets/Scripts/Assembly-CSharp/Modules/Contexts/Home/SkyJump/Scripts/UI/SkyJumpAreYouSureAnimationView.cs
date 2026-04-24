using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006BF RID: 1727
	public class SkyJumpAreYouSureAnimationView : MonoBehaviour
	{
		// Token: 0x0600361D RID: 13853 RVA: 0x00012145 File Offset: 0x00010345
		private void Awake()
		{
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00012147 File Offset: 0x00010347
		public void Initialize()
		{
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x00012149 File Offset: 0x00010349
		private void PlayAreYouSureSequence()
		{
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x0001214B File Offset: 0x0001034B
		private Tween UserJumpScaleTween()
		{
			return null;
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x0001214E File Offset: 0x0001034E
		private Tween PillowJumpScaleTween()
		{
			return null;
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00012151 File Offset: 0x00010351
		private Tween UserJumpFall()
		{
			return null;
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00012154 File Offset: 0x00010354
		private Tween FallParent()
		{
			return null;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x00012157 File Offset: 0x00010357
		private Tween MidAirRotationSampled(int sign)
		{
			return null;
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x0001215A File Offset: 0x0001035A
		public void Dispose()
		{
		}

		// Token: 0x04001E53 RID: 7763
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04001E54 RID: 7764
		[SerializeField]
		private SkyJumpUserView _userView;

		// Token: 0x04001E55 RID: 7765
		[SerializeField]
		private Transform _pillowTransform;

		// Token: 0x04001E56 RID: 7766
		[SerializeField]
		private Transform _pillowAndUserParent;

		// Token: 0x04001E57 RID: 7767
		[SerializeField]
		private SkyJumpAreYouSureAnimationConfig _animationConfig;

		// Token: 0x04001E58 RID: 7768
		private Sequence _areYouSureSequence;

		// Token: 0x04001E59 RID: 7769
		private Vector3 _initialParentPosition;
	}
}
