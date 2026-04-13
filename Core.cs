using MelonLoader;
using MelonLoader.Preferences;
using BoneLib;
using BoneLib.BoneMenu;
using UnityEngine;
using static RagdollFixPatch6.Preferences;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;


[assembly: MelonInfo(typeof(RagdollFixPatch6.Core), "RagdollFixPatch6", "1.2.0", "MajedCT", null)]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace RagdollFixPatch6
{
	public class Core : MelonMod
	{
		public static Stopwatch RagdollTimer = new Stopwatch();

		private static bool CanRagdoll = true; //if the fix should be applied or not

		private bool _sceneLoaded;

		private bool _previousRagdollState;

		private bool _currentRagdollState;

		public override void OnInitializeMelon()
		{
			((MelonBase)this).LoggerInstance.Msg($"RAGDOLL FIX: initialized ragdollfix, mod toggle: {Preferences.ModIsEnabled}");
			Hooking.OnLevelLoaded += delegate //hooking to scene to check ragdoll state or something blabla smart people stuff i dont understand
			{
				OnSceneAwake();
			};
			BoneMenuCreator();
			MelonPreferencesCreator();
		}

		private void OnSceneAwake()
		{
			_sceneLoaded = true;
			_previousRagdollState = Player.PhysicsRig._legsKinematic;
		}

		public static void RagdollCheck()
		{
			if (RagdollTimer.Elapsed.TotalSeconds < 0.5)
			{
				CanRagdoll = false;
			}
			if (RagdollTimer.Elapsed.TotalSeconds > 0.5)
			{
				CanRagdoll = true;
			}
		}

		public override void OnUpdate()
		{
			
			if (_sceneLoaded && Preferences.ModIsEnabled) //check before doing the mod stuff
			{
				if (Preferences.FlyFixIsEnabled) //check to do the fly fix or not
				{
					_currentRagdollState = Player.PhysicsRig._legsKinematic;
					if (!_previousRagdollState && _currentRagdollState) //if (unragdoll)
					{
						RagdollTimer.Stop();
						RagdollCheck();
						RagdollTimer.Reset();
						if (CanRagdoll)
						{
							Vector3 val = Player.PhysicsRig.feet.transform.position + new Vector3(0f, 0.25f, 0f); //store the position to be teleported to
							Player.RigManager.Teleport(val, true); //teleport rig to position
						}
					}
					if (_previousRagdollState && !_currentRagdollState) //if (ragdoll)
					{
						RagdollCheck();
						RagdollTimer.Start();
					}
				}
				if (!Preferences.FlyFixIsEnabled) //dont do the flyfix if its toggled off, stinky people
				{
					_currentRagdollState = Player.PhysicsRig._legsKinematic;
					if (!_previousRagdollState && _currentRagdollState)
					{
						Vector3 val = Player.PhysicsRig.feet.transform.position + new Vector3(0f, 0.25f, 0f); //store the position to be teleported to
						Player.RigManager.Teleport(val, true); //teleport rig to position
					}
				}
			}
			_previousRagdollState = _currentRagdollState;
		}
	}
}



	
