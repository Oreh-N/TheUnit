using UnityEngine;
using UnityEngine.UI;

public class LoadingView : MonoBehaviour
{
	Slider slider; // maxValue = 1
	bool _subscribed = false;

	private void Awake()
	{
		slider = GetComponent<Slider>();
		if (slider == null)
		{ Debug.Log("Loading view is not on slider"); return; }
	}

	private void Update()
	{
		if (MainController.Instance && !_subscribed)
		{ Subscribe(); }
		if (slider.value == slider.maxValue) Destroy(this);
	}

	private void OnDestroy()
	{ Unsubscribe(); }

	void Subscribe()
	{
		MainController.Instance.ProgressChanged += UpdateSliderVal; // Subscribe
		UpdateSliderVal(0);
		_subscribed = true;
	}

	void Unsubscribe() 
	{ 
		if (MainController.Instance) 
			MainController.Instance.ProgressChanged -= UpdateSliderVal;
	}

	void UpdateSliderVal(float val) => slider.value = val;
}
