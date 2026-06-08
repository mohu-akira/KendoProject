using UnityEngine;

public class EntryPoint : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void EntryPoints()
	{
		Application.targetFrameRate = 60;
	}
}
