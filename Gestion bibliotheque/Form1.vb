
Imports MySql.Data.MySqlClient

Public Class frmEmprunteurs

    Dim f As New MesFonction

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click


        f.createEmprenteurs("insert into Emprunteurs(Matricule,nom,prenom,sexe,adresse,tel,dateNaiss) values(" & txtMatricule.Text & ", '" & txtnom.Text & "','" & txtPrenom.Text & "','" & txtSexe.Text & "','" & txtAddresse.Text & "','" & txtTelephone.Text & "','" & txtDateNaiss1.Text & "')")
        MsgBox("Ajout d'emprunteurs avec succes !'")

        dgvEmprunteurs.DataSource = f.remplir_grid("select * from Emprunteurs")

    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        f.createEmprenteurs("update Emprunteurs  ")
    End Sub

    Private Sub frmEmprunteurs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvEmprunteurs.DataSource = f.remplir_grid("select * from Emprunteurs")
    End Sub

    Private Sub btnQuitter_Click(sender As Object, e As EventArgs) Handles btnQuitter.Click

        lblFact.Text = f.factoriel(Integer.Parse(txtMatricule.Text))

    End Sub

End Class
