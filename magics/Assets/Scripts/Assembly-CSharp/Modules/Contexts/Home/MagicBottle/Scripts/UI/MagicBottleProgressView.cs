using System;
using System.Collections.Generic;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x0200094E RID: 2382
	public class MagicBottleProgressView : MonoBehaviour
	{
		// Token: 0x06004F96 RID: 20374 RVA: 0x00019F86 File Offset: 0x00018186
		public void Initialize()
		{
		}

		// Token: 0x06004F97 RID: 20375 RVA: 0x00019F88 File Offset: 0x00018188
		[Button]
		public void SetProgress(int currentProgress, int maxProgress)
		{
		}

		// Token: 0x06004F98 RID: 20376 RVA: 0x00019F8A File Offset: 0x0001818A
		private void UpdateGreenBar(float progressRatio)
		{
		}

		// Token: 0x06004F99 RID: 20377 RVA: 0x00019F8C File Offset: 0x0001818C
		private void UpdateSeparators(int currentProgress, int maxProgress)
		{
		}

		// Token: 0x06004F9A RID: 20378 RVA: 0x00019F8E File Offset: 0x0001818E
		private void ClearExistingSeparators()
		{
		}

		// Token: 0x06004F9B RID: 20379 RVA: 0x00019F90 File Offset: 0x00018190
		private void OnContinueButtonClicked()
		{
		}

		// Token: 0x06004F9C RID: 20380 RVA: 0x00019F92 File Offset: 0x00018192
		private void SetInProgressText()
		{
		}

		// Token: 0x06004F9D RID: 20381 RVA: 0x00019F94 File Offset: 0x00018194
		private void SetCompletedText()
		{
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x00019F96 File Offset: 0x00018196
		public void Dispose()
		{
		}

		// Token: 0x04002DC0 RID: 11712
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x04002DC1 RID: 11713
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x04002DC2 RID: 11714
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x04002DC3 RID: 11715
		[SerializeField]
		private GameObject _greenSeparatorPrefab;

		// Token: 0x04002DC4 RID: 11716
		[SerializeField]
		private GameObject _redSeparatorPrefab;

		// Token: 0x04002DC5 RID: 11717
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04002DC6 RID: 11718
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04002DC7 RID: 11719
		private float _fullDistance;

		// Token: 0x04002DC8 RID: 11720
		private List<GameObject> _separators;
	}
}
