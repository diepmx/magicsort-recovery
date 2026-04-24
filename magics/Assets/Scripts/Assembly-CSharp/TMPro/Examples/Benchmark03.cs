using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x0200001B RID: 27
	public class Benchmark03 : MonoBehaviour
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00002261 File Offset: 0x00000461
		private void Awake()
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002263 File Offset: 0x00000463
		private void Start()
		{
		}

		// Token: 0x04000080 RID: 128
		public int NumberOfSamples;

		// Token: 0x04000081 RID: 129
		public Benchmark03.BenchmarkType Benchmark;

		// Token: 0x04000082 RID: 130
		public Font SourceFont;

		// Token: 0x02000D27 RID: 3367
		public enum BenchmarkType
		{
			// Token: 0x0400408B RID: 16523
			TMP_SDF_MOBILE,
			// Token: 0x0400408C RID: 16524
			TMP_SDF__MOBILE_SSD,
			// Token: 0x0400408D RID: 16525
			TMP_SDF,
			// Token: 0x0400408E RID: 16526
			TMP_BITMAP_MOBILE,
			// Token: 0x0400408F RID: 16527
			TEXTMESH_BITMAP
		}
	}
}
