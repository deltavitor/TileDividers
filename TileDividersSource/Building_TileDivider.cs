using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace TileDividers
{
    public class Building_TileDivider : Building
    {
        // How far one click moves the sprite in altitude. Vanilla altitude layers are ~0.0385 apart,
        // so these small steps reorder things inside the same layer without jumping to another one.
        // One click = one whole vanilla altitude layer. The divider can then reach any layer the
        // game uses (items, pawns, and the PawnUnused layer Better Trees puts trees on).
        // 1.7 order (checked in game): ... Building 15, BuildingOnTop 17, Item 18, Pawn 23, PawnUnused 24 (trees),
        // PawnState 25, Blueprint 26, MoteOverheadLow 27, MoteOverhead 28, Gas 29, Weather 31, LightingOverlay 32.
        // The top stays below Gas/Weather/lighting so the divider is not drawn over effects or left unlit.
        private const AltitudeLayer TopLayer = AltitudeLayer.MoteOverheadLow;
        private const AltitudeLayer BottomLayer = AltitudeLayer.FloorEmplacement;

        private int layerOffset;

        private int MinOffset => (int)BottomLayer - (int)def.altitudeLayer;
        private int MaxOffset => (int)TopLayer - (int)def.altitudeLayer;

        private AltitudeLayer EffectiveLayer
        {
            get
            {
                int offset = Mathf.Clamp(layerOffset, MinOffset, MaxOffset);
                return (AltitudeLayer)((int)def.altitudeLayer + offset);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref layerOffset, "tdLayerOffset", 0);
        }

        public override void Print(SectionLayer layer)
        {
            Graphic g = this.Graphic;
            if (g == null)
                return;

            Vector3 center = this.DrawPos + g.DrawOffset(this.Rotation);
            // swap the def's own altitude for the chosen layer's altitude, keeping any drawOffset.y
            center.y += Altitudes.AltitudeFor(EffectiveLayer) - Altitudes.AltitudeFor(def.altitudeLayer);

            Material mat = g.MatAt(this.Rotation, this);

            // topVerticesAltitudeBias = 0 keeps the quad flat
            Printer_Plane.PrintPlane(layer, center, g.drawSize, mat, 0f, false, null, null, 0f, 0f);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
                yield return gizmo;


            // TODO add localization support
            yield return new Command_Action
            {
                defaultLabel = "Raise layer",
                defaultDesc = "Draw this divider above other objects. Current layer: " + EffectiveLayer,
                icon = TexButton.Plus,
                action = () => ChangeLayer(+1)
            };

            // TODO add localization support
            yield return new Command_Action
            {
                defaultLabel = "Lower layer",
                defaultDesc = "Draw this divider behind other objects. Current layer: " + EffectiveLayer,
                icon = TexButton.Minus,
                action = () => ChangeLayer(-1)
            };
        }

        private void ChangeLayer(int delta)
        {
            int next = Mathf.Clamp(layerOffset + delta, MinOffset, MaxOffset);
            if (next == layerOffset)
                return;

            layerOffset = next;

            // Rebuild the part of the map mesh this thing is printed into
            if (this.Spawned)
                this.Map.mapDrawer.MapMeshDirty(this.Position, MapMeshFlagDefOf.Things);
        }
    }
}
