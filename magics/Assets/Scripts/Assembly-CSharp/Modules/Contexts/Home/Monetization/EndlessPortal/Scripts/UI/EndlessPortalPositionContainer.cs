using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000807 RID: 2055
	public class EndlessPortalPositionContainer : MonoBehaviour
	{
		// Token: 0x060041F8 RID: 16888 RVA: 0x00029D6C File Offset: 0x00027F6C
		public Vector3 GetPosition(int index)
		{
			return default(Vector3);
		}

		// Token: 0x0400259C RID: 9628
		[SerializeField]
		private List<Transform> _positions;

		// Token: 0x0400259D RID: 9629
		[SerializeField]
		private Transform _emergePoint;
	}
}
