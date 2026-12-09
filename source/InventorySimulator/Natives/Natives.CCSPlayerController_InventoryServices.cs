/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;

namespace InventorySimulator;

public static partial class Natives
{
    // Relative to m_nPersonaDataXpTrailLevel, so it follows layout changes on its own.
    private static readonly Lazy<int> _lazyCCSPlayerController_InventoryServices_m_Inventory = new(
        () =>
            Schema.GetSchemaOffset(
                "CCSPlayerController_InventoryServices",
                "m_nPersonaDataXpTrailLevel"
            ) + GameData.GetOffset("CCSPlayerController_InventoryServices::m_Inventory")
    );

    public static int CCSPlayerController_InventoryServices_m_Inventory =>
        _lazyCCSPlayerController_InventoryServices_m_Inventory.Value;
}
