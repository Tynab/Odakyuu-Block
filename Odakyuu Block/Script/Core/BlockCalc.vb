Imports System.Math

''' <summary>
''' Calculation rules with no UI, so they can be unit-tested.
''' </summary>
Public Module BlockCalc
    ''' <summary>
    ''' One module in millimetres. Inputs below MODULE_LIMIT are counted in modules.
    ''' </summary>
    Public Const MODULE_MM As Decimal = 910D

    ''' <summary>
    ''' Inputs below this value are modules, inputs from this value up are millimetres.
    ''' </summary>
    Public Const MODULE_LIMIT As Decimal = 30D

    ''' <summary>
    ''' Blocks in one box.
    ''' </summary>
    Public Const BLOCKS_PER_BOX As Integer = 12

    ''' <summary>
    ''' Convert an input to millimetres: values below 30 are modules of 910 mm.
    ''' </summary>
    ''' <param name="value">Input value.</param>
    ''' <returns>Millimetres.</returns>
    Public Function ToMillimetres(value As Decimal) As Decimal
        Return If(value < MODULE_LIMIT, value * MODULE_MM, value)
    End Function

    ''' <summary>
    ''' When a whole number of boxes would leave this many blocks or fewer over, one more box is added.
    ''' </summary>
    Public Const MIN_SPARE_BLOCKS As Integer = 6

    ''' <summary>
    ''' Number of boxes, unchanged from the original rule:
    ''' blocks = perimeter in m + total surface in m²; boxes = blocks / 12 rounded up,
    ''' plus one box when that leaves 6 blocks or fewer over (0 over included).
    ''' </summary>
    ''' <param name="perimeterM">Perimeter of the whole area, in metres (already rounded up).</param>
    ''' <param name="surfaceM2">Sum of the surfaces, in m² (each already rounded up).</param>
    ''' <returns>Boxes.</returns>
    Public Function BoxCount(perimeterM As Decimal, surfaceM2 As Decimal) As Long
        Dim blocks = perimeterM + surfaceM2
        Dim box = CLng(Ceiling(blocks / BLOCKS_PER_BOX))
        If box * BLOCKS_PER_BOX - blocks <= MIN_SPARE_BLOCKS Then
            box += 1L
        End If
        Return box
    End Function
End Module
