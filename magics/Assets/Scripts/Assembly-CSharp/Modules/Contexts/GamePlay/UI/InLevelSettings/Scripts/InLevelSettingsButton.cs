using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000302 RID: 770
	public class InLevelSettingsButton : MonoBehaviour
	{
		// Token: 0x06000E23 RID: 3619 RVA: 0x00005561 File Offset: 0x00003761
		private void Awake()
		{
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00005563 File Offset: 0x00003763
		private void Hide(InputMode inputMode)
		{
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00005565 File Offset: 0x00003765
		private void Show()
		{
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00005567 File Offset: 0x00003767
		public void PositionButtons(bool isVibrationEnabled, bool isMusicEnabled)
		{
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00005569 File Offset: 0x00003769
		public void OpenOrCloseSettings()
		{
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0000556B File Offset: 0x0000376B
		private void OpenSettings()
		{
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0000556D File Offset: 0x0000376D
		private void CloseSettings()
		{
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0000556F File Offset: 0x0000376F
		public void OnDestroy()
		{
		}

		// Token: 0x04000722 RID: 1826
		private List<Vector3> _initialGameObjectPositions;

		// Token: 0x04000723 RID: 1827
		[SerializeField]
		private Button _button;

		// Token: 0x04000724 RID: 1828
		[SerializeField]
		private SpriteRenderer _buttonImage;

		// Token: 0x04000725 RID: 1829
		[SerializeField]
		private InLevelSettingsAnimationConfig _inLevelSettingsAnimationConfig;

		// Token: 0x04000726 RID: 1830
		[SerializeField]
		private SpriteRenderer _backgroundImage;

		// Token: 0x04000727 RID: 1831
		[SerializeField]
		private Button _backGroundButton;

		// Token: 0x04000728 RID: 1832
		[SerializeField]
		private Color _backgroundTargetColor;

		// Token: 0x04000729 RID: 1833
		[SerializeField]
		private GameObject _soundContainer;

		// Token: 0x0400072A RID: 1834
		[SerializeField]
		private GameObject _vibrationContainer;

		// Token: 0x0400072B RID: 1835
		[SerializeField]
		private GameObject _musicContainer;

		// Token: 0x0400072C RID: 1836
		[SerializeField]
		private GameObject _quitContainer;

		// Token: 0x0400072D RID: 1837
		private Color _backgroundInitialColor;

		// Token: 0x0400072E RID: 1838
		private Tween _spinTween;

		// Token: 0x0400072F RID: 1839
		private Tween _backgroundTween;

		// Token: 0x04000730 RID: 1840
		private Sequence _sequence;

		// Token: 0x04000731 RID: 1841
		private bool _isOpen;

		// Token: 0x04000732 RID: 1842
		private List<GameObject> _containers;
	}
}
