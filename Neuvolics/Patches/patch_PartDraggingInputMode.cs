using System.Collections.Generic;
using MonoMod;


#pragma warning disable IDE1006
public class patch_PartDraggingInputMode
{
    [MonoModPublic]
    public List<PartDraggingInputMode.DraggedPart> draggedParts;
}

#pragma warning restore IDE1006
