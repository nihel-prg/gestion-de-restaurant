Public Class Form1
    Dim prix As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Listboisson.Items.Add("café")
        Listboisson.Items.Add("citronade")
        Listboisson.Items.Add("jus d'orange")
        Listboisson.Items.Add("Eau minérale")


    End Sub

    Private Sub btbcommander_Click(sender As Object, e As EventArgs) Handles btbcommander.Click
        Dim commande As String

        If rdpizza.Checked Then
            commande = "pizza"
            prix = 10


        ElseIf rdburger.Checked Then
            commande = "burger"
            prix = 8
        Else commande = "pate"
            prix = 15
        End If

        For Each ctrl In Grpsupplement.Controls
            If ctrl.checked Then
                commande = commande + ctrl.text
                If ctrl.text = "frommage" Then
                    prix = prix + 2

                ElseIf ctrl.text = "frites" Then
                    prix = prix + 2
                End If
            ElseIf ctrl.text = "dessert" Then
                prix = prix + 4

            End If
        Next

        commande = commande & " " & Listboisson.SelectedItem

        lblafficher.Text = commande & "total:" & prix


    End Sub




End Class
