using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000667 RID: 1639
	public class SnitchProgressView : MonoBehaviour
	{
		// Token: 0x06003111 RID: 12561 RVA: 0x00010268 File Offset: 0x0000E468
		public void Initialize()
		{
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x0001026A File Offset: 0x0000E46A
		private void UpdateProgress()
		{
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x0001026C File Offset: 0x0000E46C
		private void UpdateGreenBar(float progressRatio)
		{
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0001026E File Offset: 0x0000E46E
		private void UpdateSeparators(int maxProgress)
		{
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x00010270 File Offset: 0x0000E470
		private void ClearExistingSeparators()
		{
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x00010272 File Offset: 0x0000E472
		private void OnContinueButtonClicked()
		{
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x00010274 File Offset: 0x0000E474
		private void SetInProgressText()
		{
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x00010276 File Offset: 0x0000E476
		private void SetCompletedText()
		{
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x00010278 File Offset: 0x0000E478
		public void Dispose()
		{
		}

		// Token: 0x04001BD6 RID: 7126
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x04001BD7 RID: 7127
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x04001BD8 RID: 7128
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x04001BD9 RID: 7129
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001BDA RID: 7130
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04001BDB RID: 7131
		[SerializeField]
		private GameObject _separatorPrefab;

		// Token: 0x04001BDC RID: 7132
		private SnitchService _snitchService;

		// Token: 0x04001BDD RID: 7133
		private float _fullDistance;

		// Token: 0x04001BDE RID: 7134
		private List<GameObject> _separators;

		// Token: 0x04001BDF RID: 7135
		private const string info_localization_term = "SnitchJoinProgressText";

		// Token: 0x04001BE0 RID: 7136
		private const string info_completed_localization_term = "SnitchJoinProgressCompletedText";
	}
}
