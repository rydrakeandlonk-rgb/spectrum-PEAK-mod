using System;

[Flags]
public enum SpawnPool
{
	None = 0,
	Unused1 = 1,
	Unused2 = 2,
	MushroomCluster = 4,
	BerryBushBeach = 8,
	BerryBushJungle = 0x10,
	SpikyVine = 0x20,
	CoconutTree = 0x40,
	WillowTreeJungle = 0x80,
	JungleVine = 0x100,
	WinterberryTree = 0x200,
	LuggageBeach = 0x400,
	LuggageJungle = 0x800,
	LuggageTundra = 0x1000,
	LuggageCaldera = 0x2000,
	LuggageClimber = 0x4000,
	LuggageAncient = 0x8000,
	LuggageCursed = 0x10000,
	RespawnCoffin = 0x20000,
	Nest = 0x40000,
	GuidebookPageBeach = 0x80000,
	GuidebookPageTropics = 0x100000,
	GuidebookPageAlpine = 0x200000,
	Cactus = 0x400000,
	Redwood = 0x800000,
	LuggageMesa = 0x1000000,
	Campfire = 0x2000000,
	LuggageRoots = 0x4000000,
	All = 0x8000000,
	LuggageGloom = 0x10000000,
	LuggageCitadel = 0x20000000,
	LuggageClown = 0x40000000
}
