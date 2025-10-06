// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class voxel_mario : ModuleRules
{
	public voxel_mario(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"voxel_mario",
			"voxel_mario/Variant_Platforming",
			"voxel_mario/Variant_Platforming/Animation",
			"voxel_mario/Variant_Combat",
			"voxel_mario/Variant_Combat/AI",
			"voxel_mario/Variant_Combat/Animation",
			"voxel_mario/Variant_Combat/Gameplay",
			"voxel_mario/Variant_Combat/Interfaces",
			"voxel_mario/Variant_Combat/UI",
			"voxel_mario/Variant_SideScrolling",
			"voxel_mario/Variant_SideScrolling/AI",
			"voxel_mario/Variant_SideScrolling/Gameplay",
			"voxel_mario/Variant_SideScrolling/Interfaces",
			"voxel_mario/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
