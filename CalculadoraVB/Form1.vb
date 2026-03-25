Public Class Form1
    ' Variables para la lógica de la calculadora
    Private numeroActual As Double = 0
    Private numeroAnterior As Double = 0
    Private operacion As String = ""
    Private esNuevoNumero As Boolean = True

    ' Botón igual (=)
    Private Sub btnIgual_Click(sender As Object, e As EventArgs) Handles btnIgual.Click
        If operacion <> "" Then
            Dim resultado As Double = 0
            Select Case operacion
                Case "+"
                    resultado = numeroAnterior + numeroActual
                Case "-"
                    resultado = numeroAnterior - numeroActual
                Case "*"
                    resultado = numeroAnterior * numeroActual
                Case "/"
                    If numeroActual <> 0 Then
                        resultado = numeroAnterior / numeroActual
                    Else
                        txtPantalla.Text = "Error"
                        numeroActual = 0
                        numeroAnterior = 0
                        operacion = ""
                        esNuevoNumero = True
                        Return
                    End Case
                Case "^"
                    resultado = Math.Pow(numeroAnterior, numeroActual)
            End Select

            txtPantalla.Text = resultado.ToString()
            numeroAnterior = resultado
            numeroActual = resultado
            operacion = ""
            esNuevoNumero = True
        End If
    End Sub

    ' Botón limpiar (C)
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtPantalla.Text = "0"
        numeroActual = 0
        numeroAnterior = 0
        operacion = ""
        esNuevoNumero = True
    End Sub

    ' Botones de operaciones (+, -, *, /)
    Private Sub btnSumar_Click(sender As Object, e As EventArgs) Handles btnSumar.Click
        RealizarOperacion("+")
    End Sub

    Private Sub btnRestar_Click(sender As Object, e As EventArgs) Handles btnRestar.Click
        RealizarOperacion("-")
    End Sub

    Private Sub btnMultiplicar_Click(sender As Object, e As EventArgs) Handles btnMultiplicar.Click
        RealizarOperacion("*")
    End Sub

    Private Sub btnDividir_Click(sender As Object, e As EventArgs) Handles btnDividir.Click
        RealizarOperacion("/")
    End Sub

    Private Sub btnPotencia_Click(sender As Object, e As EventArgs) Handles btnPotencia.Click
        RealizarOperacion("^")
    End Sub

    Private Sub RealizarOperacion(op As String)
        If Not esNuevoNumero Then
            numeroAnterior = numeroActual
            operacion = op
            esNuevoNumero = True
        End If
    End Sub

    ' Botones de números (0-9) y punto decimal
    Private Sub btnNumero_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click
        Dim boton As Button = CType(sender, Button)
        Dim numero As String = boton.Text

        If esNuevoNumero Then
            txtPantalla.Text = numero
            esNuevoNumero = False
        Else
            If txtPantalla.Text = "0" Then
                txtPantalla.Text = numero
            Else
                txtPantalla.Text &= numero
            End If
        End If

        numeroActual = Double.Parse(txtPantalla.Text)
    End Sub

    Private Sub btnPunto_Click(sender As Object, e As EventArgs) Handles btnPunto.Click
        If esNuevoNumero Then
            txtPantalla.Text = "0."
            esNuevoNumero = False
        ElseIf Not txtPantalla.Text.Contains(".") Then
            txtPantalla.Text &= "."
        End If
    End Sub

    ' Botón de cambio de signo (+/-)
    Private Sub btnSigno_Click(sender As Object, e As EventArgs) Handles btnSigno.Click
        If txtPantalla.Text <> "0" Then
            If txtPantalla.Text.StartsWith("-") Then
                txtPantalla.Text = txtPantalla.Text.Substring(1)
            Else
                txtPantalla.Text = "-" & txtPantalla.Text
            End If
            numeroActual = Double.Parse(txtPantalla.Text)
        End If
    End Sub

    ' Botón de porcentaje (%)
    Private Sub btnPorcentaje_Click(sender As Object, e As EventArgs) Handles btnPorcentaje.Click
        If numeroActual <> 0 Then
            numeroActual = numeroActual / 100
            txtPantalla.Text = numeroActual.ToString()
        End If
    End Sub
End Class
