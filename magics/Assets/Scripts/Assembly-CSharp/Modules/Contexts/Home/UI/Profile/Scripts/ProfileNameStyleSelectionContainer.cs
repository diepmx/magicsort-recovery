using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200072B RID: 1835
	public class ProfileNameStyleSelectionContainer : MonoBehaviour
	{
		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x000130F6 File Offset: 0x000112F6
		// (set) Token: 0x060039A5 RID: 14757 RVA: 0x000130FE File Offset: 0x000112FE
		public ProfileNameStyleInfo ActiveNameStyleInfo { get; private set; }

		// Token: 0x060039A6 RID: 14758 RVA: 0x00013107 File Offset: 0x00011307
		private void Awake()
		{
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x00013109 File Offset: 0x00011309
		private void OnDestroy()
		{
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x0001310B File Offset: 0x0001130B
		public void Initialize(List<string> allNameStyles, ProfileNameStyleInfo activeNameStyleInfo)
		{
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x0001310D File Offset: 0x0001130D
		private List<ProfileNameStyleInfo> GetPlayerNameStyles()
		{
			return null;
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x00013110 File Offset: 0x00011310
		private void DisableEmptyNameStyles(int nameStyleCount)
		{
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x00013112 File Offset: 0x00011312
		private void OnFrameSelected(ProfileNameStyleInfo info)
		{
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x00013114 File Offset: 0x00011314
		private void UpdateFrames()
		{
		}

		// Token: 0x040020E2 RID: 8418
		[SerializeField]
		private List<ProfileNameStyleSelectionFrame> _nameStyles;

		// Token: 0x040020E4 RID: 8420
		private List<string> _allNameStyles;

		// Token: 0x040020E5 RID: 8421
		private List<string> _playerNameStyles;
	}
}
