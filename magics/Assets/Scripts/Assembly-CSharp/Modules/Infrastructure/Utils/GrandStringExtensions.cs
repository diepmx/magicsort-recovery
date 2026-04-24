using System;
using System.Text.RegularExpressions;
using TMPro;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000B1 RID: 177
	public static class GrandStringExtensions
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x000030F5 File Offset: 0x000012F5
		public static string Localize(this string str)
		{
			return null;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000030F8 File Offset: 0x000012F8
		public static string Localize(this string str, params object[] args)
		{
			return null;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000030FB File Offset: 0x000012FB
		public static string CapitalizeFirstLetter(this string str)
		{
			return null;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000030FE File Offset: 0x000012FE
		public static string StripEmojis(this string str)
		{
			return null;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00003101 File Offset: 0x00001301
		public static string ProfanityFilter(this string str)
		{
			return null;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00003104 File Offset: 0x00001304
		public static bool HasBadWords(this string str)
		{
			return false;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00003107 File Offset: 0x00001307
		public static string RemainSingleNewLine(this string str)
		{
			return null;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000310A File Offset: 0x0000130A
		public static string ReplaceUnsupportedEmoji(this string input, TMP_SpriteAsset primaryAsset, TMP_FontAsset[] fontAsset)
		{
			return null;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000310D File Offset: 0x0000130D
		private static bool HasSpriteFor(int unicode, TMP_SpriteAsset asset, TMP_FontAsset[] fontAssets)
		{
			return false;
		}

		// Token: 0x04000284 RID: 644
		private static readonly Regex EmojiRegex;
	}
}
