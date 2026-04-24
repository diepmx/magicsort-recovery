using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x02000762 RID: 1890
	public class Tab : UITouchableElement, ISelectable
	{
		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06003B88 RID: 15240 RVA: 0x00013A1B File Offset: 0x00011C1B
		// (remove) Token: 0x06003B89 RID: 15241 RVA: 0x00013A1D File Offset: 0x00011C1D
		public event Action<Tab> OnSelectSuccessEvent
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

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x00013A1F File Offset: 0x00011C1F
		public string TabName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x00029B5C File Offset: 0x00027D5C
		private SoundType GetSfxTypeForButton()
		{
			return SoundType.None;
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x00013A22 File Offset: 0x00011C22
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x00013A24 File Offset: 0x00011C24
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x00013A26 File Offset: 0x00011C26
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x00013A28 File Offset: 0x00011C28
		private void EndTouchAnimation()
		{
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x00013A2A File Offset: 0x00011C2A
		public virtual void OnSelectSuccess()
		{
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x00013A2C File Offset: 0x00011C2C
		public void ClearAllEvents()
		{
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x00013A2E File Offset: 0x00011C2E
		public void Select()
		{
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x00013A30 File Offset: 0x00011C30
		public void Deselect()
		{
		}

		// Token: 0x04002232 RID: 8754
		[SerializeField]
		protected TouchAnimationConfig _touchAnimationConfig;

		// Token: 0x04002233 RID: 8755
		public ButtonSfxType buttonSfxType;

		// Token: 0x04002235 RID: 8757
		protected bool _isTouchSuccess;

		// Token: 0x04002236 RID: 8758
		[SerializeField]
		private GameObject _selectedGameObject;

		// Token: 0x04002237 RID: 8759
		[SerializeField]
		private string _tabName;
	}
}
