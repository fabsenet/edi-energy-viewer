namespace Fabsenet.EdiEnergyViewer.Models;

public record EdiDocument
{
    public required string Id { get; set; }
    public required string DocumentName { get; set; }
    public required string DocumentUri { get; set; }
    public required string MirrorUri { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsMig { get; set; }
    public bool IsAhb { get; set; }
    public bool IsGas { get; set; }
    public bool IsStrom { get; set; }
    public bool IsStromUndOderGas { get; set; }
    public string[]? ContainedMessageTypes { get; set; }
    public bool IsGeneralDocument { get; set; }
    public required string MessageTypeVersion { get; set; }
    public DateTime DocumentDate { get; set; }
    public required string BdewProcess { get; set; }
    public required string DocumentNameRaw { get; set; }
    public required string Filename { get; set; }
    public bool IsLatestVersion { get; set; }

    public required Dictionary<int, List<int>> CheckIdentifier { get; set; }
}

public record EdiDocumentSlim
{
    public required string Id { get; set; }
    public required string DocumentName { get; set; }
    public required string DocumentNameRaw { get; set; }
    public required string DocumentUri { get; set; }
    public required string MirrorUri { get; set; }

    public required List<XmlDocumentSlim> XmlDocuments { get; set; }
    public required DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }

    public bool IsMig { get; set; }
    public bool IsAhb { get; set; }
    public string[]? ContainedMessageTypes { get; set; }
    public bool IsGeneralDocument { get; set; }
    public required string MessageTypeVersion { get; set; }
    public DateTime DocumentDate { get; set; }
    public required string BdewProcess { get; set; }
    public bool IsLatestVersion { get; set; }
    public required string Filename { get; set; }


    public List<CheckidentiferWithStats>? CheckIdentifiersWithStats { get; set; }
    public bool IsStrom { get; internal set; }
    public bool IsGas { get; internal set; }
    public bool IsStromUndOderGas { get; set; }
    public bool IsHot { get; internal set; }
}

public record XmlDocumentSlim
{
    public required string Name { get; set; }
    public required string DocumentUri { get; set; }
}

public record CheckidentiferWithStats
{
    public required int CheckIdentifier { get; init; }
    public required int LargestPageBlock { get; init; }
}

internal record EdiXmlDocument
{
    public required string Id { get; internal set; }

    public required string OriginalTitle { get; internal set; }
    public required string CleanedTitle { get; internal set; }

    public required string MessageType { get; internal set; }
    public required string MessageVersion { get; internal set; }
    public required bool IsAHB { get; internal set; }
    public required bool IsMIG { get; internal set; }

    public required int FileId { get; internal set; }
    public required DateTime ValidFrom { get; internal set; }
    public required DateTime? ValidTo { get; internal set; }
    public string? AttachmentFilename { get; internal set; }
}
