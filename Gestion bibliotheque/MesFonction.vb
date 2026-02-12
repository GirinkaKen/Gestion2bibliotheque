Imports MySql.Data.MySqlClient

Public Class MesFonction

    Function factoriel(n As Integer)
        Dim a = n, f, i As Integer
        For i = 1 To a
            f = f * i
        Next
        Return f

    End Function

    Function somme_chiffre(N As Integer)

        Dim a As Integer
        Dim somme As Integer
        a = N
        somme = 0

        While a > 0
            somme = somme + (a Mod 10)
            a = a \ 10
        End While

        Return somme
    End Function

    Function connexion()
        Dim conn As New MySqlConnection("server=localhost;user=root;database=issa;port=3307;password=Burundi*123;")
        conn.Open()

    End Function

    Function remplir_grid(Query As String) As Object
        Dim dTable As New DataTable()

        Try
            Dim conn As New MySqlConnection("server=localhost;user=root;database=issa;port=3307;password=Burundi*123;")
            conn.Open()

            Dim MyCommand2 As New MySqlCommand(Query, conn)
            Dim MyAdapter As New MySqlDataAdapter()
            MyAdapter.SelectCommand = MyCommand2

            MyAdapter.Fill(dTable)
        Catch ex As Exception
            MessageBox.Show("Erreur inconnue")

        End Try
        Return dTable

    End Function

    Function createEmprenteurs(requete As String)
        Dim conn As New MySqlConnection("server=localhost;user=root;database=issa;port=3307;password=Burundi*123;")
        conn.Open()

        Dim command As New MySqlCommand(requete, conn)
        command.CommandType = System.Data.CommandType.Text
        command.ExecuteNonQuery()
        Return 0
    End Function

End Class
