namespace Hoya.Inventory.Domain.Enums
{
    using System.ComponentModel.DataAnnotations;
    public enum MaterialType
    {
        Cotton,
        Chanderi,
        MulCotton,
        CambricCotton,
        ViscosRayon,
        Viscos,
        Modal,
        Rayon,
        Linen,
        Vatican,
        Silk,
        Georgette,
        Velett,
        Muslin,
        Other
    }

    public enum SetType
    {
        TopOnly,
        ShortKurtiOnly,
        BottomOnly,
        DupattaOnly,
        TwoPC,
        ThreePC,
        FourPC,
        FullSet,
        Saree,
        Other
    }
    public enum WorkType
    {
        None,
        Chikankari,
        Jaipuri,
        Embroidery,
        Printed,
        BlockPrint,
        HandWork,
        Unstitched,
        Zari,
        Aari,
        Other
    }
}
