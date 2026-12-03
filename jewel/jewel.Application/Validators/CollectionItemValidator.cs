using jewel.Domain.Enums;
using jewel.Domain.Exceptions;
using jewel.Domain.Model;

namespace jewel.Application.Validators;

public static class CollectionItemValidator
{
    public static void Validate(CollectionItemModel item)
    {
        if (item.ProfileId <= 0) throw new DomainExceptions("Perfil Inválido.");
        if (item.AlbumId <= 0) throw new DomainExceptions("álbum Inválido.");
        
        if (!IsValidPackaging(item.CollectionItemType, item.PackagingFormat))
            throw new DomainExceptions($"A embalagem '{item.PackagingFormat}' não é compatível com '{item.PackagingFormat}'.");
        
    }

    public static bool IsValidPackaging(CollectionItemType type, PackagingFormat? packaging) // Validação
    {
        if (packaging is null or PackagingFormat.Other or PackagingFormat.BoxSet) return true;

        return type switch
        {
            CollectionItemType.CD => packaging is PackagingFormat.JewelCase or PackagingFormat.Digipak
                or PackagingFormat.Digisleeve or PackagingFormat.SlimCase or PackagingFormat.SuperJewelBox,
            CollectionItemType.Vinyl => packaging is PackagingFormat.LP12 or PackagingFormat.Single7
                or PackagingFormat.EP10 or PackagingFormat.Gatefold or PackagingFormat.PictureDisc,
            CollectionItemType.Cassette => packaging is PackagingFormat.AcrylicCase
                or PackagingFormat.Slipcase or PackagingFormat.Clamshell,
            CollectionItemType.DVD => packaging is PackagingFormat.Amaray or PackagingFormat.Digipak
                or PackagingFormat.Steelbook or PackagingFormat.Snapper,
            _ => false
        };
    }
}