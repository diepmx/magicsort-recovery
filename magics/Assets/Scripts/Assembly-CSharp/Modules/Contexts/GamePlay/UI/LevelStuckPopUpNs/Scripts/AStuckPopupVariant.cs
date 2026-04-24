using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000309 RID: 777
	public abstract class AStuckPopupVariant : MonoBehaviour
	{
		// Token: 0x06000E3E RID: 3646 RVA: 0x000055C1 File Offset: 0x000037C1
		public void Activate(FailFlowAnimationConfig animationConfig)
		{
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000055C3 File Offset: 0x000037C3
		protected virtual void OnActivatedOnce()
		{
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000055C5 File Offset: 0x000037C5
		public virtual void Initialize()
		{
		}

		// Token: 0x06000E41 RID: 3649
		public abstract void PlayEnterAnimation();

		// Token: 0x06000E42 RID: 3650
		public abstract void PlayGiveUpAnimation();

		// Token: 0x06000E43 RID: 3651
		public abstract void PlayPlayOnAnimation();

		// Token: 0x04000748 RID: 1864
		[SerializeField]
		protected Transform _screenTopPosition;

		// Token: 0x04000749 RID: 1865
		[SerializeField]
		protected Transform _screenBottomPosition;

		// Token: 0x0400074A RID: 1866
		[SerializeField]
		protected Transform _screenLeftPosition;

		// Token: 0x0400074B RID: 1867
		[SerializeField]
		protected Transform _screenRightPosition;

		// Token: 0x0400074C RID: 1868
		[SerializeField]
		protected SpriteRenderer _background;

		// Token: 0x0400074D RID: 1869
		[SerializeField]
		protected SpriteRenderer _fullDarkBackground;

		// Token: 0x0400074E RID: 1870
		[SerializeField]
		protected Transform _coinTransform;

		// Token: 0x0400074F RID: 1871
		protected FailFlowAnimationConfig AnimationConfig;

		// Token: 0x04000750 RID: 1872
		private bool _isActivateCalled;
	}
}
