using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000735 RID: 1845
	public class ProfileSpriteSelectionContainer : MonoBehaviour
	{
		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000131BF File Offset: 0x000113BF
		// (set) Token: 0x060039D5 RID: 14805 RVA: 0x000131C7 File Offset: 0x000113C7
		public string ActiveSpriteId { get; set; }

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x060039D6 RID: 14806 RVA: 0x000131D0 File Offset: 0x000113D0
		// (remove) Token: 0x060039D7 RID: 14807 RVA: 0x000131D2 File Offset: 0x000113D2
		public event Action<string> OnProfileSpriteSelected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x000131D4 File Offset: 0x000113D4
		private void Awake()
		{
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x000131D6 File Offset: 0x000113D6
		private void OnDestroy()
		{
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x000131D8 File Offset: 0x000113D8
		private void OnFrameSelected(string id)
		{
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x000131DA File Offset: 0x000113DA
		private void SelectExceptFacebook(string id)
		{
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x000131DC File Offset: 0x000113DC
		private void SelectWithNoRule(string id)
		{
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x000131DE File Offset: 0x000113DE
		private static void UpdateSelection(string id, ProfileSpriteSelectionFrame sprite)
		{
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x000131E0 File Offset: 0x000113E0
		public void Initialize(List<ProfileSprite> profileSprites, ProfileSprite faceBookProfileSprite, string activeSpriteId, bool selectFrame = true)
		{
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x000131E2 File Offset: 0x000113E2
		private bool ValidateSpriteSizes(List<ProfileSprite> profileSprites)
		{
			return false;
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x000131E5 File Offset: 0x000113E5
		private void InitializeSprites(List<ProfileSprite> profileSprites, ProfileSprite faceBookProfileSprite, bool isSignedInToFacebook)
		{
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000131E7 File Offset: 0x000113E7
		private void LoadFacebookProfilePhoto()
		{
		}

		// Token: 0x04002115 RID: 8469
		[SerializeField]
		private ProfileSpriteSelectionFrame facebookSprite;

		// Token: 0x04002116 RID: 8470
		[SerializeField]
		private List<ProfileSpriteSelectionFrame> otherSprites;
	}
}
