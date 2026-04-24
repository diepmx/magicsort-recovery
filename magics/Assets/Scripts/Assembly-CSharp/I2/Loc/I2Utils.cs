using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
	// Token: 0x02000C69 RID: 3177
	public static class I2Utils
	{
		// Token: 0x06006FDA RID: 28634 RVA: 0x00023B14 File Offset: 0x00021D14
		public static string ReverseText(string source)
		{
			return null;
		}

		// Token: 0x06006FDB RID: 28635 RVA: 0x00023B17 File Offset: 0x00021D17
		public static string GetValidTermName(string text, bool allowCategory = false)
		{
			return null;
		}

		// Token: 0x06006FDC RID: 28636 RVA: 0x00023B1A File Offset: 0x00021D1A
		public static string SplitLine(string line, int maxCharacters)
		{
			return null;
		}

		// Token: 0x06006FDD RID: 28637 RVA: 0x00023B1D File Offset: 0x00021D1D
		public static bool FindNextTag(string line, int iStart, out int tagStart, out int tagEnd)
		{
			tagStart = 0;
			tagEnd = 0;
			return false;
		}

		// Token: 0x06006FDE RID: 28638 RVA: 0x00023B2E File Offset: 0x00021D2E
		public static string RemoveTags(string text)
		{
			return null;
		}

		// Token: 0x06006FDF RID: 28639 RVA: 0x00023B31 File Offset: 0x00021D31
		public static bool RemoveResourcesPath(ref string sPath)
		{
			return false;
		}

		// Token: 0x06006FE0 RID: 28640 RVA: 0x00023B34 File Offset: 0x00021D34
		public static bool IsPlaying()
		{
			return false;
		}

		// Token: 0x06006FE1 RID: 28641 RVA: 0x00023B37 File Offset: 0x00021D37
		public static string GetPath(this Transform tr)
		{
			return null;
		}

		// Token: 0x06006FE2 RID: 28642 RVA: 0x00023B3A File Offset: 0x00021D3A
		public static Transform FindObject(string objectPath)
		{
			return null;
		}

		// Token: 0x06006FE3 RID: 28643 RVA: 0x00023B3D File Offset: 0x00021D3D
		public static Transform FindObject(Scene scene, string objectPath)
		{
			return null;
		}

		// Token: 0x06006FE4 RID: 28644 RVA: 0x00023B40 File Offset: 0x00021D40
		public static Transform FindObject(Transform root, string objectPath)
		{
			return null;
		}

		// Token: 0x06006FE5 RID: 28645 RVA: 0x0002B11C File Offset: 0x0002931C
		public static H FindInParents<H>(Transform tr) where H : Component
		{
			return default(H);
		}

		// Token: 0x06006FE6 RID: 28646 RVA: 0x00023B43 File Offset: 0x00021D43
		public static string GetCaptureMatch(Match match)
		{
			return null;
		}

		// Token: 0x06006FE7 RID: 28647 RVA: 0x00023B46 File Offset: 0x00021D46
		public static void SendWebRequest(UnityWebRequest www)
		{
		}

		// Token: 0x06006FE8 RID: 28648 RVA: 0x00023B48 File Offset: 0x00021D48
		[CompilerGenerated]
		internal static void ReverseText_Reverse(int start, int end, ref object A_2)
		{
		}

		// Token: 0x04003F9E RID: 16286
		public const string ValidChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";

		// Token: 0x04003F9F RID: 16287
		public const string NumberChars = "0123456789";

		// Token: 0x04003FA0 RID: 16288
		public const string ValidNameSymbols = ".-_$#@*()[]{}+:?!&',^=<>~`";
	}
}
