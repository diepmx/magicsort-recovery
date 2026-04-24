using System;

namespace Spine.Unity
{
	public static class SkeletonDataCompatibility
	{
		public enum SourceType
		{
			Json = 0,
			Binary = 1
		}

		[Serializable]
		public class VersionInfo
		{
			public string rawVersion;

			public int[] version;

			public SourceType sourceType;
		}

		[Serializable]
		public class CompatibilityProblemInfo
		{
			public VersionInfo actualVersion;

			public int[][] compatibleVersions;

			public string explicitProblemDescription;

			public string DescriptionString()
			{
				return null;
			}
		}
	}
}
