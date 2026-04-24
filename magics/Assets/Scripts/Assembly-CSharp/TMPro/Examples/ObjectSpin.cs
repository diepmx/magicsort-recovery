using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x0200001E RID: 30
	public class ObjectSpin : MonoBehaviour
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00002287 File Offset: 0x00000487
		private void Awake()
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002289 File Offset: 0x00000489
		private void Update()
		{
		}

		// Token: 0x040000A1 RID: 161
		public float SpinSpeed;

		// Token: 0x040000A2 RID: 162
		public int RotationRange;

		// Token: 0x040000A3 RID: 163
		private Transform m_transform;

		// Token: 0x040000A4 RID: 164
		private float m_time;

		// Token: 0x040000A5 RID: 165
		private Vector3 m_prevPOS;

		// Token: 0x040000A6 RID: 166
		private Vector3 m_initial_Rotation;

		// Token: 0x040000A7 RID: 167
		private Vector3 m_initial_Position;

		// Token: 0x040000A8 RID: 168
		private Color32 m_lightColor;

		// Token: 0x040000A9 RID: 169
		private int frames;

		// Token: 0x040000AA RID: 170
		public ObjectSpin.MotionType Motion;

		// Token: 0x02000D29 RID: 3369
		public enum MotionType
		{
			// Token: 0x04004095 RID: 16533
			Rotation,
			// Token: 0x04004096 RID: 16534
			BackAndForth,
			// Token: 0x04004097 RID: 16535
			Translation
		}
	}
}
