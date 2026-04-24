using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000728 RID: 1832
	public class ProfileFrameSelectionContainer : MonoBehaviour
	{
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600398A RID: 14730 RVA: 0x00013086 File Offset: 0x00011286
		// (set) Token: 0x0600398B RID: 14731 RVA: 0x0001308E File Offset: 0x0001128E
		public ProfileFrameInfo ActiveFrameInfo { get; private set; }

		// Token: 0x0600398C RID: 14732 RVA: 0x00013097 File Offset: 0x00011297
		private void Awake()
		{
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x00013099 File Offset: 0x00011299
		private void OnDestroy()
		{
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x0001309B File Offset: 0x0001129B
		public void Initialize(List<string> allFrameIds, ProfileFrameInfo activeFrameInfo)
		{
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x0001309D File Offset: 0x0001129D
		private List<ProfileFrameInfo> GetPlayerFrames()
		{
			return null;
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000130A0 File Offset: 0x000112A0
		private void DisableEmptyFrames(int frameCount)
		{
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000130A2 File Offset: 0x000112A2
		private void OnFrameSelected(ProfileFrameInfo info)
		{
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x000130A4 File Offset: 0x000112A4
		private void UpdateFrames()
		{
		}

		// Token: 0x040020D5 RID: 8405
		[SerializeField]
		private List<ProfileFrameSpriteSelectionFrame> _frames;

		// Token: 0x040020D7 RID: 8407
		private List<string> _allFrameIds;

		// Token: 0x040020D8 RID: 8408
		private List<string> _playerFrameIds;
	}
}
