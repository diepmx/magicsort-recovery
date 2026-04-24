using System;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA5 RID: 2725
	public class CollectionTokenRotator : MonoBehaviour
	{
		// Token: 0x06005C8D RID: 23693 RVA: 0x0001E22C File Offset: 0x0001C42C
		private void Start()
		{
		}

		// Token: 0x06005C8E RID: 23694 RVA: 0x0001E22E File Offset: 0x0001C42E
		private void Update()
		{
		}

		// Token: 0x06005C8F RID: 23695 RVA: 0x0001E230 File Offset: 0x0001C430
		private void HandleTouchInput()
		{
		}

		// Token: 0x040035CE RID: 13774
		[Header("Rotation Settings")]
		public float swipeSensitivity;

		// Token: 0x040035CF RID: 13775
		public float inertiaDamping;

		// Token: 0x040035D0 RID: 13776
		[Header("Return to Idle Settings")]
		public float returnSpeed;

		// Token: 0x040035D1 RID: 13777
		[Header("Idle Settings")]
		public float idleAngle;

		// Token: 0x040035D2 RID: 13778
		public float idleSpeed;

		// Token: 0x040035D3 RID: 13779
		private float rotationVelocity;

		// Token: 0x040035D4 RID: 13780
		private Vector2 lastTouchPos;

		// Token: 0x040035D5 RID: 13781
		private bool dragging;

		// Token: 0x040035D6 RID: 13782
		private Quaternion initialRotation;
	}
}
