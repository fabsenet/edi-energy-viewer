using Fabsenet.EdiEnergyViewer.Util;

namespace EdiEnergyViewer.Tests;

public class CheckIdentifierPageBlocksTests
{
    [Fact]
    public void FindBlocks_EmptyPages_ReturnsNoBlocks()
    {
        Assert.Empty(CheckIdentifierPageBlocks.FindBlocks([]));
        Assert.Null(CheckIdentifierPageBlocks.FindLargestBlock([]));
    }

    [Fact]
    public void FindBlocks_SinglePage_ReturnsSinglePageBlock()
    {
        var block = Assert.Single(CheckIdentifierPageBlocks.FindBlocks([42]));
        Assert.Equal(new PageBlock(42, 42), block);
        Assert.Equal(1, block.PageCount);
    }

    [Theory]
    [InlineData(11)] // gap of 1 page (page 11)
    [InlineData(12)] // gap of 2 pages (11-12)
    [InlineData(13)] // gap of 3 pages (11-13)
    public void FindBlocks_GapUpToThreePages_IsBridgedAndIncluded(int lastGapPage)
    {
        var block = Assert.Single(CheckIdentifierPageBlocks.FindBlocks([10, lastGapPage + 1, lastGapPage + 2]));
        Assert.Equal(new PageBlock(10, lastGapPage + 2), block);
    }

    [Fact]
    public void FindBlocks_GapOfFourPages_SplitsBlocks()
    {
        var blocks = CheckIdentifierPageBlocks.FindBlocks([10, 15, 16]);
        Assert.Equal([new PageBlock(10, 10), new PageBlock(15, 16)], blocks);
    }

    [Fact]
    public void FindBlocks_TrailingPagesWithoutMention_AreNotIncluded()
    {
        var block = Assert.Single(CheckIdentifierPageBlocks.FindBlocks([5, 6, 7]));
        Assert.Equal(7, block.LastPage);
    }

    [Fact]
    public void FindBlocks_UnsortedAndDuplicatePages_AreNormalized()
    {
        var blocks = CheckIdentifierPageBlocks.FindBlocks([20, 3, 1, 3, 2, 21]);
        Assert.Equal([new PageBlock(1, 3), new PageBlock(20, 21)], blocks);
    }

    [Fact]
    public void FindBlocks_CustomMaxGapSize_IsRespected()
    {
        Assert.Equal(2, CheckIdentifierPageBlocks.FindBlocks([1, 3], maxGapSize: 0).Count);
        Assert.Single(CheckIdentifierPageBlocks.FindBlocks([1, 3], maxGapSize: 1));
    }

    [Fact]
    public void FindLargestBlock_PrefersPageSpanOverNumberOfMentions()
    {
        // 1..10 spans 10 pages with only 4 mentions, 50..55 spans 6 pages with 6 mentions.
        var largest = CheckIdentifierPageBlocks.FindLargestBlock([1, 4, 7, 10, 50, 51, 52, 53, 54, 55]);
        Assert.Equal(new PageBlock(1, 10), largest);
    }

    [Fact]
    public void FindLargestBlock_OnTie_ReturnsEarlierBlock()
    {
        var largest = CheckIdentifierPageBlocks.FindLargestBlock([1, 2, 3, 100, 101, 102]);
        Assert.Equal(new PageBlock(1, 3), largest);
    }

    /// <summary>
    /// Regression test for work item 984774: PI 55175 in "UTILMD AHB Strom 2.2 - konsolidierte
    /// Lesefassung mit Fehlerkorrekturen Stand: 19.11.2026". Pages 383-384 belong to the PI but do
    /// not mention it, which previously cut the extracted part off after page 382 (12 pages).
    /// </summary>
    [Fact]
    public void FindLargestBlock_Pi55175UtilmdAhbStrom22_ReturnsWholeSection()
    {
        int[] pages =
        [
            23, 24, 25, 26, 27, 28, 29, 30, 42, 43, 44, 45, 47,
            371, 372, 373, 374, 375, 376, 378, 379, 381, 382, 385, 387, 388, 390, 391, 392,
            395, 396, 397, 398, 399, 400, 401, 402, 403,
            942,
        ];

        var largest = CheckIdentifierPageBlocks.FindLargestBlock(pages);

        Assert.Equal(new PageBlock(371, 403), largest);
        Assert.Equal(33, largest!.Value.PageCount);
    }
}
