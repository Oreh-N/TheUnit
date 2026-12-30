using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(ILoadable))]
public class LoadingView : MonoBehaviour
{
	[SerializeField] Slider slider; // maxValue = 1
	ILoadable loadObj;
	bool _subscribed = false;

	private void Awake()
	{
		loadObj = GetComponent<ILoadable>();
		if (slider == null || loadObj == null)
		{ Debug.Log("There is no slider or script is not placed on ILoadable object"); return; }
	}

	private void Update()
	{
		if (loadObj != null && !_subscribed)
		{ Subscribe(); }
		if (slider.value == slider.maxValue) 
		{ 
			slider.gameObject.SetActive(false);
			Destroy(this); 
		}
	}

	private void OnDestroy()
	{ Unsubscribe(); }

	void Subscribe()
	{
		loadObj.ProgressChanged += UpdateSliderVal; // Subscribe
		UpdateSliderVal(0);
		_subscribed = true;
	}

	void Unsubscribe()
	{
		if (null != loadObj)
			loadObj.ProgressChanged -= UpdateSliderVal;
	}

	void UpdateSliderVal(float val) => slider.value = val;
}
