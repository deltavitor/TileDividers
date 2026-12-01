using UnityEngine;
using Verse;

namespace TileDividers
{
    // Vanilla Graphic.MeshAt swaps width and height for East/West facings (it assumes the sprite is
    // rotated). Our textures are already drawn per facing, so we always use the same unswapped size.
    // We use this to ensure the blueprints look good
    public class Graphic_TileDivider : Graphic_Multi
    {
        public override Mesh MeshAt(Rot4 rot)
        {
            return MeshPool.GridPlane(this.drawSize);
        }
    }
}
