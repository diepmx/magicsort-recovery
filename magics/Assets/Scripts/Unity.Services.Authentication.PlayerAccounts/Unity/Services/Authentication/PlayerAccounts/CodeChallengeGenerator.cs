using System.Text;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class CodeChallengeGenerator
	{
		private const int k_CodeLength = 128;

		private const string k_CodeChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

		private readonly StringBuilder m_CodeBuilder;

		internal CodeChallengeGenerator()
		{
		}

		public string GenerateCode()
		{
			return null;
		}

		public string GenerateStateString()
		{
			return null;
		}

		public static string S256EncodeChallenge(string code)
		{
			return null;
		}

		private static string UrlSafeBase64Encode(byte[] input)
		{
			return null;
		}
	}
}
