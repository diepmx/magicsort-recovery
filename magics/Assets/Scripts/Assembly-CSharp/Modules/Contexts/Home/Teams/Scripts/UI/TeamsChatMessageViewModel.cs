using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000518 RID: 1304
	[Serializable]
	public class TeamsChatMessageViewModel
	{
		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x0000D2BA File Offset: 0x0000B4BA
		public bool HelpCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0000D2BD File Offset: 0x0000B4BD
		public void IncreaseHelpCount()
		{
		}

		// Token: 0x040014D5 RID: 5333
		public string MessageId;

		// Token: 0x040014D6 RID: 5334
		public string SenderId;

		// Token: 0x040014D7 RID: 5335
		public int Type;

		// Token: 0x040014D8 RID: 5336
		public string Text;

		// Token: 0x040014D9 RID: 5337
		public string UserName;

		// Token: 0x040014DA RID: 5338
		public string AvatarId;

		// Token: 0x040014DB RID: 5339
		public string AvatarUrl;

		// Token: 0x040014DC RID: 5340
		public long CreatedAt;

		// Token: 0x040014DD RID: 5341
		public bool FromMe;

		// Token: 0x040014DE RID: 5342
		public string FrameId;

		// Token: 0x040014DF RID: 5343
		public string NameStyleId;

		// Token: 0x040014E0 RID: 5344
		public int HelpCount;

		// Token: 0x040014E1 RID: 5345
		public bool CanHelp;

		// Token: 0x040014E2 RID: 5346
		public int RequiredHelpCount;

		// Token: 0x040014E3 RID: 5347
		public bool CanClaimMagicPass;
	}
}
