using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	[CreateAssetMenu(fileName = "LobbyIconCollectibleAnimationConfig", menuName = "Configs/LobbyIconCollectibleAnimationConfig", order = 1)]
	public class LobbyIconCollectibleAnimationConfig : ScriptableObject
	{
		[SerializeField]
		private Vector3 _initialScale;

		[SerializeField]
		private Vector3 _spawnScale;

		[SerializeField]
		private float _spawnScaleDuration;

		[SerializeField]
		private AnimationCurve _spawnScaleAnimationCurve;

		[SerializeField]
		private float _fadeInDuration;

		[SerializeField]
		private float _idleDuration;

		[SerializeField]
		private Vector3 _jumpScale;

		[FormerlySerializedAs("_jumpDuration")]
		[SerializeField]
		private float _jumpScaleDuration;

		[FormerlySerializedAs("_jumpAnimationCurve")]
		[SerializeField]
		private AnimationCurve _jumpScaleAnimationCurve;

		[SerializeField]
		private float _moveDuration;

		[SerializeField]
		private float _lobbyIconScaleUpDuration;

		[SerializeField]
		private Vector3 _lobbyIconScaleAmount;

		[SerializeField]
		private float _lobbyIconScaleDownDuration;

		[SerializeField]
		private AnimationCurve _moveAnimationCurve;

		public Vector3 InitialScale => default(Vector3);

		public float FadeInDuration => 0f;

		public float IdleDuration => 0f;

		public Vector3 JumpScale => default(Vector3);

		public float JumpScaleDuration => 0f;

		public float MoveDuration => 0f;

		public float LobbyIconScaleUpDuration => 0f;

		public Vector3 LobbyIconScaleAmount => default(Vector3);

		public float LobbyIconScaleDownDuration => 0f;

		public AnimationCurve MoveAnimationCurve => null;

		public Vector3 SpawnScale => default(Vector3);

		public float SpawnScaleDuration => 0f;

		public AnimationCurve SpawnScaleAnimationCurve => null;

		public AnimationCurve JumpScaleAnimationCurve => null;
	}
}
