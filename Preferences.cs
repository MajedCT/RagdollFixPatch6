using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MelonLoader;
using BoneLib;
using BoneLib.BoneMenu;
using UnityEngine;

namespace RagdollFixPatch6
{
	internal class Preferences 
	{
		private static MelonPreferences_Category MelonPrefCategory { get; set; }
		private static MelonPreferences_Entry<bool> ModMelonPref { get; set; } //melonpref for mod toggle
		public static bool ModIsEnabled { get; private set; }
		private static MelonPreferences_Entry<bool> FlyFixMelonPref { get; set; } //melonpref for flyfix 
		public static bool FlyFixIsEnabled { get; private set; }
		private static MelonPreferences_Entry<bool> VelocityFixMelonPref { get; set; } //melonpref for velocityfix
		public static bool VelocityFixIsEnabled { get; private set; }


		public static void MelonPreferencesCreator() //Creating melonprefs to save settings
		{
			MelonPrefCategory = MelonPreferences.CreateCategory("Ragdoll Fix Patch 6");
			ModMelonPref = MelonPrefCategory.CreateEntry<bool>("ModIsEnabled", true);
			ModIsEnabled = ModMelonPref.Value;
			FlyFixMelonPref = MelonPrefCategory.CreateEntry<bool>("FlyFixIsEnabled", true);
			FlyFixIsEnabled = FlyFixMelonPref.Value;
			VelocityFixMelonPref = MelonPrefCategory.CreateEntry<bool>("VelocityFixIsEnabled", true);
			VelocityFixIsEnabled = VelocityFixMelonPref.Value;
		}

		public static void BoneMenuCreator()
		{

			Page mainPage = Page.Root.CreatePage("Ragdoll Fix", Color.yellow, 0, true);
			mainPage.CreateBool("Mod Toggle", Color.white, true, (Action<bool>)OnModEnabled);
			mainPage.CreateBool("Flight Fix (Recommended: ON)", Color.white, true, (Action<bool>)OnFlyFixEnabled);
			mainPage.CreateBool("Velocity Fix (Recommended: ON)", Color.white, true, (Action<bool>)OnVelocityFixEnabled);
		}

		private static void OnModEnabled(bool value)
		{
			ModIsEnabled = value;
			ModMelonPref.Value = value;
			MelonPrefCategory.SaveToFile(false);
		}

		private static void OnFlyFixEnabled(bool value)
		{
			FlyFixIsEnabled = value;
			FlyFixMelonPref.Value = value;
			MelonPrefCategory.SaveToFile(false);
		}

		private static void OnVelocityFixEnabled(bool value)
		{
			VelocityFixIsEnabled = value;
			VelocityFixMelonPref.Value = value;
			MelonPrefCategory.SaveToFile(false);
		}

	}
}
