using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class HapticsRequirementsChecker
{
	// Token: 0x0600000C RID: 12 RVA: 0x00002109 File Offset: 0x00000309
	public static bool DeviceMeetsMinimumRequirements()
	{
		return false;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000210C File Offset: 0x0000030C
	private static bool DeviceSupportsMinimumPlatformVersion()
	{
		return false;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000210F File Offset: 0x0000030F
	private static AndroidJavaObject GetVibratorService()
	{
		return null;
	}

	// Token: 0x04000005 RID: 5
	private const int ANDROID_8_API_LEVEL = 26;

	// Token: 0x04000006 RID: 6
	private static bool? cachedResult;
}
