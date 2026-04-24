using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x0200030E RID: 782
	public class LevelTextAnimationHandler : MonoBehaviour
	{
		// Token: 0x06000E5B RID: 3675 RVA: 0x0000560D File Offset: 0x0000380D
		private void Awake()
		{
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0000560F File Offset: 0x0000380F
		public void Init(GameUIViewConfig viewConfig, FailFlowAnimationConfig animationConfig)
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00005611 File Offset: 0x00003811
		private void SetParentInitialPositions(int bottleRowCount)
		{
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00005613 File Offset: 0x00003813
		private void OnDestroy()
		{
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00005615 File Offset: 0x00003815
		private void ShowLevelTextInitial()
		{
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00005617 File Offset: 0x00003817
		private void PlayLevelEntranceAnimationSignal(int bottleRowCount)
		{
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00005619 File Offset: 0x00003819
		private void ShowLevelTextQuit()
		{
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0000561B File Offset: 0x0000381B
		private void ShowLevelTextStuck()
		{
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0000561D File Offset: 0x0000381D
		private void HideLevelTextQuit()
		{
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0000561F File Offset: 0x0000381F
		private void HideLevelTextStuck()
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00005621 File Offset: 0x00003821
		private void HideLevelTextImmediately()
		{
		}

		// Token: 0x040007B6 RID: 1974
		[SerializeField]
		private Vector3 _screenTopInitialPosition;

		// Token: 0x040007B7 RID: 1975
		[SerializeField]
		private Vector3 _screenTopLeftInitialPosition;

		// Token: 0x040007B8 RID: 1976
		[SerializeField]
		private Vector3 _screenTopRightInitialPosition;

		// Token: 0x040007B9 RID: 1977
		[SerializeField]
		private Transform _levelTextTransform;

		// Token: 0x040007BA RID: 1978
		[SerializeField]
		private Transform _leftTopPanelTransform;

		// Token: 0x040007BB RID: 1979
		[SerializeField]
		private Transform _rightTopPanelTransform;

		// Token: 0x040007BC RID: 1980
		[SerializeField]
		private bool _isDaily;

		// Token: 0x040007BD RID: 1981
		private FailFlowAnimationConfig _animationConfig;

		// Token: 0x040007BE RID: 1982
		private GameUIViewConfig _viewConfig;

		// Token: 0x040007BF RID: 1983
		private Vector3 _levelTextInitialPosition;

		// Token: 0x040007C0 RID: 1984
		private Vector3 _leftTopPanelInitialPosition;

		// Token: 0x040007C1 RID: 1985
		private Vector3 _rightTopPanelInitialPosition;
	}
}
