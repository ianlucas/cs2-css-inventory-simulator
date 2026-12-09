/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Ian Lucas. All rights reserved.
 *  Licensed under the MIT License. See License.txt in the project root for license information.
 *--------------------------------------------------------------------------------------------*/

using CounterStrikeSharp.API.Core;

namespace InventorySimulator;

public static class CCSPlayerPawnExtensions
{
    extension(CCSPlayerPawn self)
    {
        public bool IsAbleToApplySpray(IntPtr ptr = 0)
        {
            return Natives.CCSPlayerPawn_IsAbleToApplySpray.Invoke(self.Handle, ptr, 0, 0)
                == nint.Zero;
        }

        public void SetModelFromLoadout()
        {
            Natives.CCSPlayerPawn_SetModelFromLoadout.Invoke(self.Handle);
        }

        public void SetModelFromClass()
        {
            Natives.CCSPlayerPawn_SetModelFromClass.Invoke(self.Handle);
        }

        public void RefreshGloves()
        {
            self.ItemServices?.As<CCSPlayer_ItemServices>().GiveDefaultWearables();
        }

        public void SyncGlovesBodygroup()
        {
            self.AcceptInput(
                "SetBodygroup",
                value: $"first_or_third_person,{(self.EconGloves.Initialized ? 1 : 0)}"
            );
        }
    }
}
