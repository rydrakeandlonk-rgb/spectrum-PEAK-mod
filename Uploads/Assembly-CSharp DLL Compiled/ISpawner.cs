using System.Collections.Generic;
using Photon.Pun;

public interface ISpawner
{
	List<PhotonView> TrySpawnItems();
}
