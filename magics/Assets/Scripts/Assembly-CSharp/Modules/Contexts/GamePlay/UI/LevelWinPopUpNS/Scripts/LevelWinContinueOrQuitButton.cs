using System;
using DG.Tweening;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002ED RID: 749
	public class LevelWinContinueOrQuitButton : MonoBehaviour
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x000053AD File Offset: 0x000035AD
		public void Awake()
		{
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x000053AF File Offset: 0x000035AF
		public void ShowWithAnimation(float delay)
		{
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000053B1 File Offset: 0x000035B1
		public void Hide()
		{
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000053B3 File Offset: 0x000035B3
		private void QuitLevel()
		{
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x000053B5 File Offset: 0x000035B5
		public void OnDestroy()
		{
		}

		// Token: 0x040006A9 RID: 1705
		[SerializeField]
		private Button _button;

		// Token: 0x040006AA RID: 1706
		[SerializeField]
		private float _showDuration;

		// Token: 0x040006AB RID: 1707
		[SerializeField]
		private AnimationCurve _showAnimationCurve;

		// Token: 0x040006AC RID: 1708
		[SerializeField]
		private GameObject _parentGameObject;

		// Token: 0x040006AD RID: 1709
		[SerializeField]
		private AdRequestSource _adRequestSource;

		// Token: 0x040006AE RID: 1710
		private Tween _showTween;
	}
}
