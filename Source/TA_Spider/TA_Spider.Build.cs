// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TA_Spider : ModuleRules
{
	public TA_Spider(ReadOnlyTargetRules Target) : base(Target)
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
			"TA_Spider",
			"TA_Spider/Variant_Platforming",
			"TA_Spider/Variant_Platforming/Animation",
			"TA_Spider/Variant_Combat",
			"TA_Spider/Variant_Combat/AI",
			"TA_Spider/Variant_Combat/Animation",
			"TA_Spider/Variant_Combat/Gameplay",
			"TA_Spider/Variant_Combat/Interfaces",
			"TA_Spider/Variant_Combat/UI",
			"TA_Spider/Variant_SideScrolling",
			"TA_Spider/Variant_SideScrolling/AI",
			"TA_Spider/Variant_SideScrolling/Gameplay",
			"TA_Spider/Variant_SideScrolling/Interfaces",
			"TA_Spider/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
