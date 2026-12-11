namespace Fabsenet.EdiEnergyViewer.Util;

/// <summary>
/// A contiguous range of PDF pages (inclusive on both ends).
/// </summary>
public readonly record struct PageBlock(int FirstPage, int LastPage)
{
    public int PageCount => LastPage - FirstPage + 1;
}

/// <summary>
/// Groups the pages on which a check identifier (Prüfidentifikator) is mentioned into blocks.
/// Pages that belong to a check identifier do not always mention it textually (e.g. continuation
/// pages of a large table), so gaps of up to <see cref="DefaultMaxGapSize"/> pages are bridged,
/// provided that a page mentioning the check identifier follows the gap. Bridged gap pages are
/// part of the resulting block; trailing pages after the last mention are not.
/// </summary>
public static class CheckIdentifierPageBlocks
{
    public const int DefaultMaxGapSize = 3;

    public static List<PageBlock> FindBlocks(IEnumerable<int> pages, int maxGapSize = DefaultMaxGapSize)
    {
        ArgumentNullException.ThrowIfNull(pages);
        ArgumentOutOfRangeException.ThrowIfNegative(maxGapSize);

        var blocks = new List<PageBlock>();
        int? firstPage = null;
        var lastPage = 0;

        foreach (var page in pages.Distinct().Order())
        {
            if (firstPage == null)
            {
                firstPage = page;
            }
            else if (page - lastPage - 1 > maxGapSize)
            {
                blocks.Add(new PageBlock(firstPage.Value, lastPage));
                firstPage = page;
            }
            lastPage = page;
        }

        if (firstPage != null)
        {
            blocks.Add(new PageBlock(firstPage.Value, lastPage));
        }

        return blocks;
    }

    /// <summary>
    /// Returns the block spanning the most pages (gap pages included); on a tie the earlier block wins.
    /// Returns <c>null</c> if <paramref name="pages"/> is empty.
    /// </summary>
    public static PageBlock? FindLargestBlock(IEnumerable<int> pages, int maxGapSize = DefaultMaxGapSize)
    {
        PageBlock? largest = null;
        foreach (var block in FindBlocks(pages, maxGapSize))
        {
            if (largest == null || block.PageCount > largest.Value.PageCount)
            {
                largest = block;
            }
        }
        return largest;
    }
}
