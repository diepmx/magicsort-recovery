using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000560 RID: 1376
	public class TeamMessageView : BasicView
	{
		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600298D RID: 10637 RVA: 0x0000E012 File Offset: 0x0000C212
		// (set) Token: 0x0600298E RID: 10638 RVA: 0x0000E01A File Offset: 0x0000C21A
		public override int Id { get; set; }

		// Token: 0x0600298F RID: 10639 RVA: 0x0000E023 File Offset: 0x0000C223
		public override void Initialize()
		{
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0000E025 File Offset: 0x0000C225
		public override void Recycle()
		{
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000293DC File Offset: 0x000275DC
		public virtual Vector3 GetSizeByContent(TeamsChatMessageViewModel message)
		{
			return default(Vector3);
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x0000E027 File Offset: 0x0000C227
		public virtual void SetMessage(TeamsChatMessageViewModel message)
		{
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x0000E029 File Offset: 0x0000C229
		public virtual Task RefreshView()
		{
			return null;
		}

		// Token: 0x04001646 RID: 5702
		[SerializeField]
		protected UIElement _uiElement;
	}
}
