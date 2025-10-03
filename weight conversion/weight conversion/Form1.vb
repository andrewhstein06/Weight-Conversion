'Andrew Stein

'To convert either pounds to kilos or kilos to pounds

'12/9/2021
Option Strict On
Public Class Form1
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtInputWeight.Clear()
        txtOutputWeight.Clear()
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        'checks if input is numeric
        If IsNumeric(txtInputWeight.Text) Then
            Dim strInputWeight As String
            Dim dblInputWeight As Double
            strInputWeight = txtInputWeight.Text
            dblInputWeight = Convert.ToDecimal(strInputWeight)
            'checks if input is greater than 0
            If dblInputWeight > 0 Then
                Dim dblOutputWeight As Double
                Const cdblConvertionRate As Double = 2.2046
                'checks radio button to see which one is checked
                If radPoundsToKilos.Checked Then
                    dblOutputWeight = dblInputWeight / cdblConvertionRate
                    txtOutputWeight.Text = ("The weight of the patient is " & dblOutputWeight.ToString("N3") & " Kilograms")
                Else
                    dblOutputWeight = dblInputWeight * cdblConvertionRate
                    txtOutputWeight.Text = ("The weight of the patient is " & dblOutputWeight.ToString("N3") & " Pounds")
                End If

            Else
                MsgBox("Please enter a value greater than 0")
            End If

        Else
            MsgBox("Please enter a numeric value")
        End If
    End Sub
End Class
'Pounds     Kilos
'154.322     70
' 200      90.719
'55.115      25