// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TheGauntletTwo : ModuleRules
{
	public TheGauntletTwo(ReadOnlyTargetRules Target) : base(Target)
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
			"TheGauntletTwo",
			"TheGauntletTwo/Variant_Platforming",
			"TheGauntletTwo/Variant_Platforming/Animation",
			"TheGauntletTwo/Variant_Combat",
			"TheGauntletTwo/Variant_Combat/AI",
			"TheGauntletTwo/Variant_Combat/Animation",
			"TheGauntletTwo/Variant_Combat/Gameplay",
			"TheGauntletTwo/Variant_Combat/Interfaces",
			"TheGauntletTwo/Variant_Combat/UI",
			"TheGauntletTwo/Variant_SideScrolling",
			"TheGauntletTwo/Variant_SideScrolling/AI",
			"TheGauntletTwo/Variant_SideScrolling/Gameplay",
			"TheGauntletTwo/Variant_SideScrolling/Interfaces",
			"TheGauntletTwo/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
