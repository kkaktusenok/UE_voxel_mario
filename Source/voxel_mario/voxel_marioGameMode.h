// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "voxel_marioGameMode.generated.h"

/**
 *  Simple GameMode for a third person game
 */
UCLASS(abstract)
class Avoxel_marioGameMode : public AGameModeBase
{
	GENERATED_BODY()

public:
	
	/** Constructor */
	Avoxel_marioGameMode();
};



