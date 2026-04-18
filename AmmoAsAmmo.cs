// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: Copyright (c) 2026 Matthew Penner

// using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Entities.Constants;
using CounterStrikeSharp.API.Modules.Memory;

namespace AmmoAsAmmo;

public class AmmoAsAmmo : BasePlugin
{
	public override string ModuleName => "Ammo As Ammo";

	public override string ModuleVersion => "0.0.1";

	public override void Load(bool hotReload)
	{
		RegisterListener<Listeners.OnMapStart>(OnMapStart);
	}

	private void OnMapStart(string mapName)
	{
		AddTimer(1.0f, () => {
			foreach (var data in DefaultWpnData.Values)
			{
				if (data.ItemDefIndex == 0)
				{
					continue;
				}

				var vdata = VirtualFunctions.GetCSWeaponDataFromKey(-1, data.ItemDefIndex.ToString());
				if (vdata == null)
				{
					continue;
				}

				if (data.AmmoSize != 0 && vdata.ReserveAmmoAsClips)
				{
					vdata.ReserveAmmoAsClips = false;
					vdata.PrimaryReserveAmmoMax = data.AmmoSize;
				}
			}
		});
	}

	private class WeaponDefaultData(long index, gear_slot_t slot, string name, string simple, int price = 0, int clip = 0, int ammo = 0)
	{
		public readonly long ItemDefIndex = index;
		public readonly gear_slot_t Slot = slot;
		public readonly string RealName = name;
		public readonly string SimpleName = simple;
		public readonly int Price = price;
		public readonly int ClipSize = clip;
		public readonly int AmmoSize = ammo;
		public float Impact;
		public float Radius;
		public float Duration;
		public string? Model;
	}

	private static readonly Dictionary<CsItem, WeaponDefaultData> DefaultWpnData = new()
	{
		// None
		{ CsItem.Kevlar, new(0, gear_slot_t.GEAR_SLOT_INVALID, "none", "No Weapon", 1000) },

		// Items
		{ CsItem.C4, new(49, gear_slot_t.GEAR_SLOT_UTILITY, "weapon_c4", "C4") { Radius = 1000.0f, Impact = 500.0f, Model = "weapons/warcraft/bomb/horde/weapon_horde_bomb_ag2.vmdl" } },
		{ CsItem.Taser, new(31, gear_slot_t.GEAR_SLOT_UTILITY, "weapon_taser", "Taser") { Model = "weapons/generic/taser/weapon_taser_ag2.vmdl" } },

		// Knives
		{ CsItem.Knife, new(42, gear_slot_t.GEAR_SLOT_KNIFE, "weapon_knife", "Knife") { Model = "weapons/generic/knife_ct/weapon_knife_ct_ag2.vmdl" } },

		// Grenades
		{ CsItem.SmokeGrenade, new(45, gear_slot_t.GEAR_SLOT_GRENADES, "weapon_smokegrenade", "Smoke Grenade", 300) { Radius = 225.0f, Duration = 18.0f, Model = "weapons/generic/smokegrenade/weapon_smokegrenade_ag2.vmdl" } },
		{ CsItem.FlashbangGrenade, new(43, gear_slot_t.GEAR_SLOT_GRENADES, "weapon_flashbang", "Flashbang", 200) { Model = "weapons/generic/flashbang/weapon_flashbang_ag2.vmdl" } },
		{ CsItem.HEGrenade, new(44, gear_slot_t.GEAR_SLOT_GRENADES, "weapon_hegrenade", "Grenade", 300) { Impact = 100, Radius = 350, Model = "weapons/generic/hegrenade/weapon_hegrenade_ag2.vmdl" } },
		{ CsItem.Molotov, new(46, gear_slot_t.GEAR_SLOT_GRENADES, "weapon_molotov", "Molotov", 400) { Radius = 225, Duration = 7.0f, Model = "weapons/generic/molotov/weapon_molotov_ag2.vmdl" } },
		{ CsItem.IncendiaryGrenade, new(48, gear_slot_t.GEAR_SLOT_GRENADES,"weapon_incgrenade", "Incendiary Grenade", 600) { Radius = 225, Duration = 7.0f, Model = "weapons/generic/incendiary/weapon_incgrenade_ag2.vmdl" } },
		{ CsItem.DecoyGrenade, new(47, gear_slot_t.GEAR_SLOT_GRENADES, "weapon_decoy", "Decoy Grenade", 50) { Model = "weapons/generic/decoy/weapon_decoy_ag2.vmdl" } },

		// Pistols
		{ CsItem.Deagle, new(1, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_deagle", "Desert Eagle", 700, 7, 35) },
		{ CsItem.Glock, new(4, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_glock", "Glock-18", 200, 20, 120) },
		{ CsItem.USPS, new(61, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_usp_silencer", "USP-S", 200, 12, 24) },
		{ CsItem.HKP2000, new(32, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_hkp2000", "P2000", 200, 13, 52) },
		{ CsItem.Elite, new(2, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_elite", "Dual Berettas", 300, 30, 120) },
		{ CsItem.Tec9, new(30, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_tec9", "Tec-9", 500, 18, 90) },
		{ CsItem.P250, new(36, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_p250", "P250", 300, 13, 26) },
		{ CsItem.CZ75, new(63, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_cz75a", "CZ75-Auto", 500, 12, 12) },
		{ CsItem.FiveSeven, new(3, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_fiveseven", "Five-Seven", 500, 20, 100) },
		{ CsItem.Revolver, new(64, gear_slot_t.GEAR_SLOT_PISTOL, "weapon_revolver", "R8 Revolver", 600, 8, 8) },

		// Shotguns
		{ CsItem.MAG7, new(27, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_mag7", "MAG-7", 1300, 5, 32) },
		{ CsItem.Nova, new(35, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_nova", "Nova", 1050, 8, 32) },
		{ CsItem.SawedOff, new(29, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_sawedoff", "Sawed-Off", 1100, 7, 32) },
		{ CsItem.XM1014, new(25, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_xm1014", "XM1014", 2000, 7, 32) },

		// SMG
		{ CsItem.Mac10, new(17, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_mac10", "MAC-10", 1050, 30, 100) },
		{ CsItem.MP9, new(34, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_mp9", "MP9", 1250, 30, 120) },
		{ CsItem.MP7, new(33, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_mp7", "MP7", 1500, 30, 120) },
		{ CsItem.P90, new(19, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_p90", "P90", 2350, 50, 100) },
		{ CsItem.MP5, new(23, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_mp5sd", "MP5-SD", 1500, 30, 120) },
		{ CsItem.Bizon, new(26, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_bizon", "PP-Bizon", 1400, 64, 120) },
		{ CsItem.UMP45, new(24, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_ump45", "UMP-45", 1200, 25, 100) },

		// Rifle
		{ CsItem.AK47, new(7, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_ak47", "AK-47", 2700, 30, 90) },
		{ CsItem.M4A1S, new(60, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_m4a1_silencer", "M4A1-S", 2900, 20, 90) },
		{ CsItem.M4A1, new(16, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_m4a1", "M4A4", 2900, 30, 80) },
		{ CsItem.GalilAR, new(13, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_galilar", "Galil AR", 1800, 35, 90) },
		{ CsItem.Famas, new(10, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_famas", "Famas", 1950, 25, 90) },
		{ CsItem.SG553, new(39, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_sg556", "SG 553", 3000, 30, 90) },
		{ CsItem.AUG, new(8, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_aug", "AUG", 3300, 30, 90) },

		// LMG
		{ CsItem.M249, new(14, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_m249", "M249", 5200, 100, 200) },
		{ CsItem.Negev, new(28, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_negev", "Negev", 5400, 150, 300) },

		// Sniper
		{ CsItem.AWP, new(9, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_awp", "AWP", 4750, 5, 30) },
		{ CsItem.SSG08, new(40, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_ssg08", "SSG 08", 1700, 10, 90) },
		{ CsItem.SCAR20, new(38, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_scar20", "SCAR-20", 5000, 20, 90) },
		{ CsItem.G3SG1, new(11, gear_slot_t.GEAR_SLOT_RIFLE, "weapon_g3sg1", "G3SG1", 5000, 20, 90) },
	};
}
