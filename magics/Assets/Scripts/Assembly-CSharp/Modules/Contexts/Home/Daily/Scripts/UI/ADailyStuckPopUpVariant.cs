using System;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B27 RID: 2855
	public abstract class ADailyStuckPopUpVariant : MonoBehaviour
	{
		// Token: 0x06006274 RID: 25204 RVA: 0x0002019E File Offset: 0x0001E39E
		public void Activate(FailFlowAnimationConfig animationConfig, string infoText)
		{
		}

		// Token: 0x06006275 RID: 25205
		public abstract void PlayEnterAnimation();

		// Token: 0x06006276 RID: 25206
		public abstract void PlayGiveUpAnimation();

		// Token: 0x06006277 RID: 25207
		public abstract void PlayPlayOnAnimation();

		// Token: 0x040038C5 RID: 14533
		[SerializeField]
		protected Transform _screenTopPosition;

		// Token: 0x040038C6 RID: 14534
		[SerializeField]
		protected Transform _screenBottomPosition;

		// Token: 0x040038C7 RID: 14535
		[SerializeField]
		protected Transform _screenLeftPosition;

		// Token: 0x040038C8 RID: 14536
		[SerializeField]
		protected Transform _screenRightPosition;

		// Token: 0x040038C9 RID: 14537
		[SerializeField]
		protected SpriteRenderer _background;

		// Token: 0x040038CA RID: 14538
		[SerializeField]
		protected SpriteRenderer _fullDarkBackground;

		// Token: 0x040038CB RID: 14539
		[SerializeField]
		protected Transform _coinTransform;

		// Token: 0x040038CC RID: 14540
		[SerializeField]
		private TextMeshPro[] _infoTexts;

		// Token: 0x040038CD RID: 14541
		protected FailFlowAnimationConfig AnimationConfig;
	}
}
