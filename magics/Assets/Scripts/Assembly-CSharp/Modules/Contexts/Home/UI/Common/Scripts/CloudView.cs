using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006F6 RID: 1782
	public class CloudView : MonoBehaviour
	{
		// Token: 0x06003816 RID: 14358 RVA: 0x0001299B File Offset: 0x00010B9B
		public void Update()
		{
		}

		// Token: 0x04001F97 RID: 8087
		[SerializeField]
		private Vector3 _speed;

		// Token: 0x04001F98 RID: 8088
		[SerializeField]
		private Vector3 _maxPosition;

		// Token: 0x04001F99 RID: 8089
		[SerializeField]
		private float _speedScalar;

		// Token: 0x04001F9A RID: 8090
		[SerializeField]
		private bool _reverseDirection;
	}
}
