using UnityEngine;

namespace RefExtraQuestsConfig;

public class Ticker : MonoBehaviour
{
	public Ticker(nint ptr)
		: base(ptr)
	{
	}

	private void Update()
	{
		Plugin.Inst?.Tick();
	}
}
