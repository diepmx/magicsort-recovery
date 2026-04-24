using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004ED RID: 1261
	public class TowerCatView : MonoBehaviour
	{
		// Token: 0x060024EE RID: 9454 RVA: 0x0000C874 File Offset: 0x0000AA74
		public void Initialize()
		{
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0000C876 File Offset: 0x0000AA76
		public void PlayCatAnimation(CatState catState)
		{
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0000C878 File Offset: 0x0000AA78
		public void PlayCatAnimation(string anim)
		{
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0000C87A File Offset: 0x0000AA7A
		public void PlayAnimationWithTime(CatState catState, float time)
		{
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0000C87C File Offset: 0x0000AA7C
		public void SetConfig(TowerAnimationsConfig config)
		{
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0000C87E File Offset: 0x0000AA7E
		public void SetLocalPositionY(Vector3 position)
		{
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0000C880 File Offset: 0x0000AA80
		public Tween CatRiseSequence(Vector3 position)
		{
			return null;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0000C883 File Offset: 0x0000AA83
		private Tween SampleRotation(float duration)
		{
			return null;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0000C886 File Offset: 0x0000AA86
		public Sequence CatFallSequence(float yPosition, float duration)
		{
			return null;
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0000C889 File Offset: 0x0000AA89
		private string GetAnimKeyForState(CatState state)
		{
			return null;
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public void Dispose()
		{
		}

		// Token: 0x040013D3 RID: 5075
		[SerializeField]
		private Animator _animator;

		// Token: 0x040013D4 RID: 5076
		private TowerAnimationsConfig _animationConfig;

		// Token: 0x040013D5 RID: 5077
		private CatState _catState;

		// Token: 0x040013D6 RID: 5078
		private Sequence _catRiseSequence;

		// Token: 0x040013D7 RID: 5079
		private Sequence _catFallSequence;
	}
}
