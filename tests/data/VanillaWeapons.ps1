# The weapons of Terraria that a recipe of the mod asks for (D-094): how far into the game each is (the scale of
# RecipeLinesSourceSmokeTest) and how it is had, again and again, read out of the 1.4.4.9 with
# tools\engine-bench.ps1 -Vanilla. "chest" is a kind of chest every world has many of, whose things also come in the
# crates one fishes. A name that starts with Eternia is a recipe group: either of its weapons.
$vanillaWeapons = @{
    # blades and fists
    EterniaEvilSword = @{ Stage = 2; Had = "made" }; FieryGreatsword = @{ Stage = 3; Had = "made" }; BladeofGrass = @{ Stage = 2; Had = "made" }
    NightsEdge = @{ Stage = 3; Had = "made" }; Excalibur = @{ Stage = 6; Had = "made" }; ChlorophyteSaber = @{ Stage = 7; Had = "made" }
    SolarEruption = @{ Stage = 10; Had = "made" }; ThornChakram = @{ Stage = 2; Had = "made" }; ChlorophyteWarhammer = @{ Stage = 7; Had = "made" }
    Pwnhammer = @{ Stage = 4; Had = "always from the Wall of Flesh" }
    # spears, for the shields
    EterniaIceBlade = @{ Stage = 1; Had = "chest" }; EterniaChestSpear = @{ Stage = 1; Had = "chest" }; EterniaMythrilHalberd = @{ Stage = 4; Had = "made" }
    Gungnir = @{ Stage = 6; Had = "made" }; ChlorophytePartisan = @{ Stage = 7; Had = "made" }; DayBreak = @{ Stage = 10; Had = "made" }
    # staves and books
    EterniaSparkWand = @{ Stage = 1; Had = "chest" }; EterniaFireStaff = @{ Stage = 3; Had = "chest" }; EterniaStormStaff = @{ Stage = 1; Had = "chest" }
    EterniaGemStaff = @{ Stage = 1; Had = "made" }; EterniaFineStaff = @{ Stage = 1; Had = "made" }; EterniaEvilStaff = @{ Stage = 2; Had = "orb" }
    EterniaOldBook = @{ Stage = 3; Had = "chest" }; EterniaEvilBook = @{ Stage = 4; Had = "made" }; IceRod = @{ Stage = 4; Had = "bought" }
    CrystalStorm = @{ Stage = 4; Had = "made" }; RainbowRod = @{ Stage = 6; Had = "made" }; NebulaArcanum = @{ Stage = 10; Had = "made" }; NebulaBlaze = @{ Stage = 10; Had = "made" }
    # bows and guns
    DemonBow = @{ Stage = 2; Had = "made" }; TendonBow = @{ Stage = 2; Had = "made" }; MoltenFury = @{ Stage = 3; Had = "made" }; EterniaGoldBow = @{ Stage = 1; Had = "made" }
    EterniaMythrilRepeater = @{ Stage = 4; Had = "made" }; ChlorophyteShotbow = @{ Stage = 7; Had = "made" }; Phantasm = @{ Stage = 10; Had = "made" }
    DaedalusStormbow = @{ Stage = 4; Had = "one in four from the Hallowed Mimic, which a Key of Light calls" }
    FlintlockPistol = @{ Stage = 1; Had = "bought" }; Minishark = @{ Stage = 1; Had = "bought" }; Shotgun = @{ Stage = 4; Had = "bought" }; Boomstick = @{ Stage = 2; Had = "chest" }
    EterniaOrbGun = @{ Stage = 2; Had = "orb" }; PhoenixBlaster = @{ Stage = 3; Had = "made" }; VortexBeater = @{ Stage = 10; Had = "made" }
    SpaceGun = @{ Stage = 2; Had = "made" }; OnyxBlaster = @{ Stage = 4; Had = "made" }; SuperStarCannon = @{ Stage = 6; Had = "made" }
    # whips and staves of the summoner
    ThornWhip = @{ Stage = 2; Had = "made" }; BoneWhip = @{ Stage = 3; Had = "made" }; SwordWhip = @{ Stage = 6; Had = "made" }; ImpStaff = @{ Stage = 3; Had = "made" }
    SpiderStaff = @{ Stage = 4; Had = "made" }; OpticStaff = @{ Stage = 6; Had = "made" }; StardustCellStaff = @{ Stage = 10; Had = "made" }
}
