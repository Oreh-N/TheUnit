using System;

public interface ILoadable
{

	public event Action<float> ProgressChanged;

	void RegisterProgress(int progress);
}
