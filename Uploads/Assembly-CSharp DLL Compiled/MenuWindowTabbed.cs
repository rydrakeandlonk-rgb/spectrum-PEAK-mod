using System.Collections.Generic;

public class MenuWindowTabbed : MenuWindow
{
	protected List<MenuWindow> tabs = new List<MenuWindow>();

	private int currentTab;

	public virtual int startOnTab => 0;

	internal override void Open()
	{
		InitTabs();
		base.Open();
		SelectTab(startOnTab);
	}

	protected virtual void InitTabs()
	{
	}

	public void SelectTab(int index)
	{
		if (tabs.Count <= index || index < 0)
		{
			return;
		}
		for (int i = 0; i < tabs.Count; i++)
		{
			if (i == index)
			{
				tabs[i].Open();
			}
			else
			{
				tabs[i].Close();
			}
		}
		currentTab = index;
	}

	public void SelectNextTab(bool forward)
	{
		currentTab += (forward ? 1 : (-1));
		if (currentTab >= tabs.Count)
		{
			currentTab = 0;
		}
		else if (currentTab < 0)
		{
			currentTab = tabs.Count - 1;
		}
		SelectTab(currentTab);
	}
}
