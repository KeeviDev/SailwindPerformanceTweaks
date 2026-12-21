using HarmonyLib;
using UnityEngine;

namespace PerformanceTweaks.Runtime
{
    /// <summary>
    /// Keeps the 3D rope of a mooring line under the line's place aboard, so that it rides with the boat.
    /// </summary>
    internal static class MooringRopeHome
    {
        private static readonly AccessTools.FieldRef<PickupableBoatMooringRope, Transform> PlaceAboardOf =
            AccessTools.FieldRefAccess<PickupableBoatMooringRope, Transform>("initialParent");

        /// <summary>
        /// Moves <paramref name="cloth"/>, the 3D rope of <paramref name="rope"/>, under the place aboard of the
        /// mooring line <paramref name="rope"/> belongs to, positioned there as the game positions a new 3D rope.
        /// </summary>
        public static void MoveAboard(ClothRope cloth, RopeEffect rope)
        {
            PickupableBoatMooringRope line = rope.GetComponent<PickupableBoatMooringRope>();
            if (line == null)
                return;

            Transform placeAboard = PlaceAboardOf(line);
            if (placeAboard == null || cloth.transform.parent == placeAboard)
                return;

            cloth.transform.parent = placeAboard;
            cloth.transform.localPosition = Vector3.zero;
            cloth.transform.rotation = placeAboard.rotation;
        }
    }
}
