Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class BlockCalcTests
    <TestMethod>
    Public Sub ToMillimetres_ModulesBelow30()
        Assert.AreEqual(910D, ToMillimetres(1D))
        Assert.AreEqual(2275D, ToMillimetres(2.5D))
        Assert.AreEqual(30D, ToMillimetres(30D))
        Assert.AreEqual(1500D, ToMillimetres(1500D))
    End Sub

    <TestMethod>
    Public Sub Area_RoundsUpToWholeUnits()
        Dim a = New Area With {.W = 3640D, .H = 2730D}
        Assert.AreEqual(13D, a.PArea()) ' (3.64 + 2.73) * 2 = 12.74 m
        Assert.AreEqual(10D, a.SArea()) ' 9.9372 m²
    End Sub

    <TestMethod>
    Public Sub Area_ExactValuesDoNotRoundUp()
        Dim a = New Area With {.W = 1000D, .H = 2000D}
        Assert.AreEqual(6D, a.PArea())
        Assert.AreEqual(2D, a.SArea())
    End Sub

    <TestMethod>
    Public Sub BoxCount_KeepsCurrentFormula()
        ' box = Ceiling((P + S) / 12), plus one box when 6 blocks or fewer are left over
        Assert.AreEqual(1L, BoxCount(1D, 0D))    ' 1 block: 11 over
        Assert.AreEqual(2L, BoxCount(6D, 0D))    ' 6 blocks: 6 over -> one more
        Assert.AreEqual(2L, BoxCount(7D, 0D))    ' 7 blocks: 5 over -> one more
        Assert.AreEqual(2L, BoxCount(10D, 2D))   ' 12 blocks: 0 over -> one more
        Assert.AreEqual(2L, BoxCount(13D, 0D))   ' 13 blocks: 11 over
        Assert.AreEqual(2L, BoxCount(17D, 0D))   ' 17 blocks: 7 over
        Assert.AreEqual(3L, BoxCount(18D, 0D))   ' 18 blocks: 6 over -> one more
        Assert.AreEqual(3L, BoxCount(19D, 5D))   ' 24 blocks: 0 over -> one more
        Assert.AreEqual(3L, BoxCount(25D, 0D))   ' 25 blocks: 11 over
        Assert.AreEqual(36L, BoxCount(18D, 0D) * BLOCKS_PER_BOX)
    End Sub
End Class
