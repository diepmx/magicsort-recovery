using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Chest.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B11 RID: 2833
	public class BroomStreakMainStepView : MonoBehaviour, IBroomStreakStepView, IDisposable
	{
		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06006183 RID: 24963 RVA: 0x0001FD99 File Offset: 0x0001DF99
		// (set) Token: 0x06006184 RID: 24964 RVA: 0x0001FDA1 File Offset: 0x0001DFA1
		public bool IsUnlocked { get; set; }

		// Token: 0x06006185 RID: 24965 RVA: 0x0001FDAA File Offset: 0x0001DFAA
		public void Initialize(BroomStreakStepViewModel viewModel)
		{
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x0001FDAC File Offset: 0x0001DFAC
		public void Unlock()
		{
		}

		// Token: 0x06006187 RID: 24967 RVA: 0x0001FDAE File Offset: 0x0001DFAE
		public Tween UnlockWithAnimation()
		{
			return null;
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x0001FDB1 File Offset: 0x0001DFB1
		public void Lock()
		{
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x0001FDB3 File Offset: 0x0001DFB3
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x0002A8AC File Offset: 0x00028AAC
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600618B RID: 24971 RVA: 0x0002A8C4 File Offset: 0x00028AC4
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x0001FDB5 File Offset: 0x0001DFB5
		public Sequence RevealRewards()
		{
			return null;
		}

		// Token: 0x0600618D RID: 24973 RVA: 0x0001FDB8 File Offset: 0x0001DFB8
		public void PlayCheckPointUnlockAnimation()
		{
		}

		// Token: 0x0600618E RID: 24974 RVA: 0x0001FDBA File Offset: 0x0001DFBA
		public void SetCheckPointUnlocked()
		{
		}

		// Token: 0x0600618F RID: 24975 RVA: 0x0001FDBC File Offset: 0x0001DFBC
		public void OpenToolbar()
		{
		}

		// Token: 0x06006190 RID: 24976 RVA: 0x0001FDBE File Offset: 0x0001DFBE
		public void Dispose()
		{
		}

		// Token: 0x0400384D RID: 14413
		[SerializeField]
		private TextMeshPro _stepText;

		// Token: 0x0400384E RID: 14414
		[SerializeField]
		private ParticleSystem _unlockParticle;

		// Token: 0x0400384F RID: 14415
		[SerializeField]
		private SpriteRenderer _mainStepIcon;

		// Token: 0x04003850 RID: 14416
		[SerializeField]
		public ChestView _chestView;

		// Token: 0x04003851 RID: 14417
		[SerializeField]
		private BroomStreakAnimationsConfig _animationsConfig;

		// Token: 0x04003852 RID: 14418
		[SerializeField]
		private SpriteRenderer _platformRenderer;

		// Token: 0x04003853 RID: 14419
		[SerializeField]
		private Animator _checkPointAnimator;

		// Token: 0x04003854 RID: 14420
		[SerializeField]
		private GameObject _checkPointGameObject;

		// Token: 0x04003855 RID: 14421
		[SerializeField]
		private Transform _balconyLeftPivot;

		// Token: 0x04003856 RID: 14422
		private Sequence _unlockSequence;

		// Token: 0x04003857 RID: 14423
		private bool _isCheckPoint;

		// Token: 0x04003858 RID: 14424
		private bool _isRewardClaimedAlready;
	}
}
