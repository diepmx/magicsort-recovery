using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF1 RID: 2801
	public class BroomStreakCatView : MonoBehaviour
	{
		// Token: 0x06005FC3 RID: 24515 RVA: 0x0001F3E1 File Offset: 0x0001D5E1
		public void Initialize()
		{
		}

		// Token: 0x06005FC4 RID: 24516 RVA: 0x0001F3E3 File Offset: 0x0001D5E3
		public void SetMainCatType(bool isMainCat)
		{
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x0001F3E5 File Offset: 0x0001D5E5
		public void PlayCatAnimation(BroomStreakCatState catState)
		{
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x0001F3E7 File Offset: 0x0001D5E7
		public void PlayCatAnimation(string anim)
		{
		}

		// Token: 0x06005FC7 RID: 24519 RVA: 0x0001F3E9 File Offset: 0x0001D5E9
		public void PlayAnimationWithTime(BroomStreakCatState catState, float time)
		{
		}

		// Token: 0x06005FC8 RID: 24520 RVA: 0x0001F3EB File Offset: 0x0001D5EB
		public void SetConfig(BroomStreakAnimationsConfig config)
		{
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x0001F3ED File Offset: 0x0001D5ED
		public void SetLocalPositionY(Vector3 position)
		{
		}

		// Token: 0x06005FCA RID: 24522 RVA: 0x0001F3EF File Offset: 0x0001D5EF
		public Tween CatRiseSequence(Vector3 position)
		{
			return null;
		}

		// Token: 0x06005FCB RID: 24523 RVA: 0x0001F3F2 File Offset: 0x0001D5F2
		private Tween SampleRotation(float duration)
		{
			return null;
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x0001F3F5 File Offset: 0x0001D5F5
		public Sequence CatFallSequence(float yPosition, float duration)
		{
			return null;
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x0001F3F8 File Offset: 0x0001D5F8
		private string GetAnimKeyForState(BroomStreakCatState state)
		{
			return null;
		}

		// Token: 0x06005FCE RID: 24526 RVA: 0x0001F3FB File Offset: 0x0001D5FB
		public void Dispose()
		{
		}

		// Token: 0x04003780 RID: 14208
		[SerializeField]
		private Animator _animator;

		// Token: 0x04003781 RID: 14209
		[SerializeField]
		private GameObject _mainCat;

		// Token: 0x04003782 RID: 14210
		[SerializeField]
		private GameObject _failCat;

		// Token: 0x04003783 RID: 14211
		private BroomStreakAnimationsConfig _animationConfig;

		// Token: 0x04003784 RID: 14212
		private BroomStreakCatState _catState;

		// Token: 0x04003785 RID: 14213
		private Sequence _catRiseSequence;

		// Token: 0x04003786 RID: 14214
		private Sequence _catFallSequence;
	}
}
