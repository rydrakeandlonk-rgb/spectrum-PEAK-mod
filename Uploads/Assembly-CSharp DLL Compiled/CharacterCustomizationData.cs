using System;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;
using Zorro.Core.Serizalization;

[Serializable]
public class CharacterCustomizationData : IBinarySerializable
{
	[SerializeField]
	public int currentSkin;

	[SerializeField]
	public int currentAccessory;

	[SerializeField]
	public int currentEyes;

	[SerializeField]
	public int currentMouth;

	[FormerlySerializedAs("currentFit")]
	[SerializeField]
	public int currentOutfit;

	[SerializeField]
	public int currentHat;

	[SerializeField]
	public int currentSash;

	[SerializeField]
	public int currentMedal;

	public void Serialize(BinarySerializer serializer)
	{
		serializer.WriteInt(currentSkin);
		serializer.WriteInt(currentAccessory);
		serializer.WriteInt(currentEyes);
		serializer.WriteInt(currentMouth);
		serializer.WriteInt(currentOutfit);
		serializer.WriteInt(currentHat);
		serializer.WriteInt(currentSash);
		serializer.WriteInt(currentMedal);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		currentSkin = deserializer.ReadInt();
		currentAccessory = deserializer.ReadInt();
		currentEyes = deserializer.ReadInt();
		currentMouth = deserializer.ReadInt();
		currentOutfit = deserializer.ReadInt();
		currentHat = deserializer.ReadInt();
		currentSash = deserializer.ReadInt();
		currentMedal = deserializer.ReadInt();
		CorrectValues();
	}

	public void CorrectValues()
	{
		if (Object.op_Implicit((Object)(object)Singleton<Customization>.Instance))
		{
			if (currentSkin >= Singleton<Customization>.Instance.skins.Length)
			{
				currentSkin = 0;
			}
			if (currentEyes >= Singleton<Customization>.Instance.eyes.Length)
			{
				currentEyes = 0;
			}
			if (currentMouth >= Singleton<Customization>.Instance.mouths.Length)
			{
				currentMouth = 0;
			}
			if (currentAccessory >= Singleton<Customization>.Instance.accessories.Length)
			{
				currentAccessory = 0;
			}
			if (currentOutfit >= Singleton<Customization>.Instance.fits.Length)
			{
				currentOutfit = 0;
			}
			if (currentHat >= Singleton<Customization>.Instance.hats.Length)
			{
				currentHat = 0;
			}
			if (currentSash >= Singleton<Customization>.Instance.sashes.Length)
			{
				currentSash = Singleton<Customization>.Instance.sashes.Length - 1;
			}
			if (currentMedal >= Singleton<Customization>.Instance.medals.Length)
			{
				currentMedal = 0;
			}
		}
	}

	public override string ToString()
	{
		return string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", new object[8] { currentSkin, currentAccessory, currentEyes, currentMouth, currentOutfit, currentHat, currentSash, currentMedal });
	}
}
