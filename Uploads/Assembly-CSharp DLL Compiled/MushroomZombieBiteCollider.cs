using Peak.Afflictions;
using UnityEngine;

public class MushroomZombieBiteCollider : MonoBehaviour
{
	public MushroomZombie parentZombie;

	public float lastBitLocalCharacter;

	private void OnTriggerEnter(Collider other)
	{
		if (!(Time.time - lastBitLocalCharacter < 5f) && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal)
		{
			lastBitLocalCharacter = Time.time;
			if (character.data.isSkeleton)
			{
				character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, parentZombie.biteInitialInjury / 8f * 2f);
			}
			else
			{
				character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, parentZombie.biteInitialInjury);
			}
			character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Spores, parentZombie.biteInitialSpores);
			Affliction_ZombieBite affliction = new Affliction_ZombieBite(parentZombie.totalBiteSporesTime, parentZombie.biteDelayBeforeSpores, parentZombie.biteSporesPerSecond);
			character.refs.afflictions.AddAffliction(affliction);
			character.Fall(parentZombie.biteStunTime);
			parentZombie.OnBitCharacter(character);
		}
	}
}
