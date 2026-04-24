using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000688 RID: 1672
	public class SkyJumpWithStageAreYouSureAnimationView : MonoBehaviour
	{
		// Token: 0x06003343 RID: 13123 RVA: 0x000110E0 File Offset: 0x0000F2E0
		private void Awake()
		{
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x000110E2 File Offset: 0x0000F2E2
		public void Initialize()
		{
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x000110E4 File Offset: 0x0000F2E4
		private void PlayAreYouSureSequence()
		{
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x000110E6 File Offset: 0x0000F2E6
		private Tween UserJumpScaleTween()
		{
			return null;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000110E9 File Offset: 0x0000F2E9
		private Tween PillowJumpScaleTween()
		{
			return null;
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000110EC File Offset: 0x0000F2EC
		private Tween UserJumpFall()
		{
			return null;
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x000110EF File Offset: 0x0000F2EF
		private Tween FallParent()
		{
			return null;
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x000110F2 File Offset: 0x0000F2F2
		private Tween MidAirRotationSampled(int sign)
		{
			return null;
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000110F5 File Offset: 0x0000F2F5
		public void Dispose()
		{
		}

		// Token: 0x04001CC9 RID: 7369
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04001CCA RID: 7370
		[SerializeField]
		private SkyJumpWithStageUserView _userView;

		// Token: 0x04001CCB RID: 7371
		[SerializeField]
		private Transform _pillowTransform;

		// Token: 0x04001CCC RID: 7372
		[SerializeField]
		private Transform _pillowAndUserParent;

		// Token: 0x04001CCD RID: 7373
		[SerializeField]
		private SkyJumpWithStageAreYouSureAnimationConfig _animationConfig;

		// Token: 0x04001CCE RID: 7374
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x04001CCF RID: 7375
		private Sequence _areYouSureSequence;

		// Token: 0x04001CD0 RID: 7376
		private Vector3 _initialParentPosition;
	}
}
