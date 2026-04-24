using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.PreLevelPopUpNS.Scripts
{
	// Token: 0x020002E0 RID: 736
	public class GamePlaySceneToHomeSceneButton : MonoBehaviour
	{
		// Token: 0x06000D6D RID: 3437 RVA: 0x0000529B File Offset: 0x0000349B
		public void Awake()
		{
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0000529D File Offset: 0x0000349D
		[Button]
		public void ShowWithAnimation(float delay)
		{
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0000529F File Offset: 0x0000349F
		public void Hide()
		{
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000052A1 File Offset: 0x000034A1
		private void QuitLevel()
		{
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x000052A3 File Offset: 0x000034A3
		public void OnDestroy()
		{
		}

		// Token: 0x0400067F RID: 1663
		[SerializeField]
		private Button _button;

		// Token: 0x04000680 RID: 1664
		[SerializeField]
		private float _showDuration;

		// Token: 0x04000681 RID: 1665
		[SerializeField]
		private AnimationCurve _showAnimationCurve;

		// Token: 0x04000682 RID: 1666
		[SerializeField]
		private GameObject _parentGameObject;

		// Token: 0x04000683 RID: 1667
		private Tween _showTween;
	}
}
