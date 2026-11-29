using System.Collections.Generic;
using Photon.Pun;

namespace Peak;

public class EndgameFlareSpawner : SingleItemSpawner
{
	public override List<PhotonView> TrySpawnItems()
	{
		if (!Ascents.shouldSpawnFlare)
		{
			return new List<PhotonView>();
		}
		return base.TrySpawnItems();
	}
}
