using System;
using System.Collections.Generic;
using UnityEngine;

public class AdjustThreadDispatcher : MonoBehaviour
{
	private static readonly Queue<Action> executionQueue;

	private static AdjustThreadDispatcher instance;

	public static void RunOnMainThread(Action action)
	{
	}

	private void Update()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Initialize()
	{
	}
}
