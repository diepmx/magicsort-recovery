using System;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000554 RID: 1364
	public class HelpSupportRewardController : MonoBehaviour
	{
		// Token: 0x0600292E RID: 10542 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		private void Awake()
		{
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x0000DEFA File Offset: 0x0000C0FA
		private void OnDestroy()
		{
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		private void PlayAnimation(Vector3 referencePos, int amount)
		{
		}

		// Token: 0x040015F1 RID: 5617
		[SerializeField]
		private HelpSupportRewardViewFactory _factory;

		// Token: 0x040015F2 RID: 5618
		[SerializeField]
		private Vector3 _animationOffset;

		// Token: 0x040015F3 RID: 5619
		[SerializeField]
		private Transform _parent;
	}
}
