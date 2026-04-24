using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000739 RID: 1849
	public class ProfileTokenSelectionContainer : MonoBehaviour
	{
		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060039F6 RID: 14838 RVA: 0x00013239 File Offset: 0x00011439
		// (set) Token: 0x060039F7 RID: 14839 RVA: 0x00013241 File Offset: 0x00011441
		public string ActiveTokenId { get; private set; }

		// Token: 0x060039F8 RID: 14840 RVA: 0x0001324A File Offset: 0x0001144A
		private void Awake()
		{
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x0001324C File Offset: 0x0001144C
		private void OnDestroy()
		{
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x0001324E File Offset: 0x0001144E
		public void Initialize(List<ProfileTokenSprite> allTokenSprites, string activeTokenId)
		{
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x00013250 File Offset: 0x00011450
		private List<ProfileTokenSprite> GetPlayerTokenSprites()
		{
			return null;
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x00013253 File Offset: 0x00011453
		private ProfileTokenSprite GetTokenSpriteById(string tokenId)
		{
			return null;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x00013256 File Offset: 0x00011456
		private void DisableEmptyTokenSprites(int tokenCount)
		{
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x00013258 File Offset: 0x00011458
		private void OnFrameSelected(string id)
		{
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x0001325A File Offset: 0x0001145A
		public void SetActiveTokenId(string tokenId)
		{
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x0001325C File Offset: 0x0001145C
		private void UpdateTokenFrames()
		{
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x0001325E File Offset: 0x0001145E
		private void OpenActiveCollectionTokenPopUp(ProfileTokenSprite tokenSprite)
		{
		}

		// Token: 0x0400212E RID: 8494
		[SerializeField]
		private List<ProfileTokenSpriteSelectionFrame> _tokenSprites;

		// Token: 0x04002130 RID: 8496
		private List<ProfileTokenSprite> _allTokenSprites;
	}
}
