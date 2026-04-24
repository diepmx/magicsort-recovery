using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x0200001D RID: 29
	public class CameraController : MonoBehaviour
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00002277 File Offset: 0x00000477
		private void Awake()
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002279 File Offset: 0x00000479
		private void Start()
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000227B File Offset: 0x0000047B
		private void LateUpdate()
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000227D File Offset: 0x0000047D
		private void GetPlayerInput()
		{
		}

		// Token: 0x04000088 RID: 136
		private Transform cameraTransform;

		// Token: 0x04000089 RID: 137
		private Transform dummyTarget;

		// Token: 0x0400008A RID: 138
		public Transform CameraTarget;

		// Token: 0x0400008B RID: 139
		public float FollowDistance;

		// Token: 0x0400008C RID: 140
		public float MaxFollowDistance;

		// Token: 0x0400008D RID: 141
		public float MinFollowDistance;

		// Token: 0x0400008E RID: 142
		public float ElevationAngle;

		// Token: 0x0400008F RID: 143
		public float MaxElevationAngle;

		// Token: 0x04000090 RID: 144
		public float MinElevationAngle;

		// Token: 0x04000091 RID: 145
		public float OrbitalAngle;

		// Token: 0x04000092 RID: 146
		public CameraController.CameraModes CameraMode;

		// Token: 0x04000093 RID: 147
		public bool MovementSmoothing;

		// Token: 0x04000094 RID: 148
		public bool RotationSmoothing;

		// Token: 0x04000095 RID: 149
		private bool previousSmoothing;

		// Token: 0x04000096 RID: 150
		public float MovementSmoothingValue;

		// Token: 0x04000097 RID: 151
		public float RotationSmoothingValue;

		// Token: 0x04000098 RID: 152
		public float MoveSensitivity;

		// Token: 0x04000099 RID: 153
		private Vector3 currentVelocity;

		// Token: 0x0400009A RID: 154
		private Vector3 desiredPosition;

		// Token: 0x0400009B RID: 155
		private float mouseX;

		// Token: 0x0400009C RID: 156
		private float mouseY;

		// Token: 0x0400009D RID: 157
		private Vector3 moveVector;

		// Token: 0x0400009E RID: 158
		private float mouseWheel;

		// Token: 0x0400009F RID: 159
		private const string event_SmoothingValue = "Slider - Smoothing Value";

		// Token: 0x040000A0 RID: 160
		private const string event_FollowDistance = "Slider - Camera Zoom";

		// Token: 0x02000D28 RID: 3368
		public enum CameraModes
		{
			// Token: 0x04004091 RID: 16529
			Follow,
			// Token: 0x04004092 RID: 16530
			Isometric,
			// Token: 0x04004093 RID: 16531
			Free
		}
	}
}
