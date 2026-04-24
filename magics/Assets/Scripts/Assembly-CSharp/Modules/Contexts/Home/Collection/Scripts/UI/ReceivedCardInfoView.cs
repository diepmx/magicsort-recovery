using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8D RID: 2701
	[Serializable]
	public class ReceivedCardInfoView
	{
		// Token: 0x040034D8 RID: 13528
		public Transform Parent;

		// Token: 0x040034D9 RID: 13529
		public CollectionCardView CardView;

		// Token: 0x040034DA RID: 13530
		public ProfileFrameView ProfileFrameView;

		// Token: 0x040034DB RID: 13531
		public ProfileNameStyleView PlayerNameView;

		// Token: 0x040034DC RID: 13532
		public ProfileImageView ProfileImage;
	}
}
