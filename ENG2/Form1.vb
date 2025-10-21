Public Class Form1

    ' --- Déclaration des variables globales (visibles dans tout le formulaire) ---
    Dim Nam As String
    Dim Clas As String
    Dim Sector As String
    Dim Ag As Integer
    Dim Sex As String

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuration du DataGridView
        dgvEtudiants.ColumnCount = 5
        dgvEtudiants.Columns(0).Name = "NAME"
        dgvEtudiants.Columns(1).Name = "CLASS"
        dgvEtudiants.Columns(2).Name = "SECTOR"
        dgvEtudiants.Columns(3).Name = "AGE"
        dgvEtudiants.Columns(4).Name = "GENDER"

        ' Ajout des options de sexe
        cbSexe.Items.Add("Man")
        cbSexe.Items.Add("Girl")
    End Sub

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        ' Vérification des champs
        If txtNom.Text = "" Or txtClasse.Text = "" Or txtFiliere.Text = "" Or txtAge.Text = "" Or cbSexe.Text = "" Then
            MessageBox.Show("⚠️ Veuillez remplir tous les champs avant d'enregistrer.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' -- Affectation des valeurs dans les variables ---
        Nam = txtNom.Text
        Clas = txtClasse.Text
        Sector = txtFiliere.Text

        ' Vérifier que l'âge est un nombre valide
        If Not Integer.TryParse(txtAge.Text, Ag) Then
            MessageBox.Show("L'âge doit être un nombre valide.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Sex = cbSexe.Text

        ' --- Ajout dans le tableau ---
        dgvEtudiants.Rows.Add(Nam, Clas, Sector, Ag, Sex)
        MessageBox.Show("✅ Les informations ont été enregistrées avec succès !", "Enregistrement réussi", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' --- Réinitialisation des champs ---
        txtNom.Clear()
        txtClasse.Clear()
        txtFiliere.Clear()
        txtAge.Clear()
        cbSexe.SelectedIndex = -1
    End Sub

    Private Sub dgvEtudiants_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEtudiants.CellClick
        ' --- Charger les données sélectionnées dans les champs ---
        If e.RowIndex >= 0 Then
            Dim ligne As DataGridViewRow = dgvEtudiants.Rows(e.RowIndex)
            txtNom.Text = ligne.Cells(0).Value.ToString()
            txtClasse.Text = ligne.Cells(1).Value.ToString()
            txtFiliere.Text = ligne.Cells(2).Value.ToString()
            txtAge.Text = ligne.Cells(3).Value.ToString()
            cbSexe.Text = ligne.Cells(4).Value.ToString()
        End If
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        ' --- Vérifier qu'une ligne est sélectionnée ---
        If dgvEtudiants.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner une ligne à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' --- Récupération des nouvelles valeurs ---
        Nam = txtNom.Text
        Clas = txtClasse.Text
        Sector = txtFiliere.Text

        If Not Integer.TryParse(txtAge.Text, Ag) Then
            MessageBox.Show("L'âge doit être un nombre valide.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Sex = cbSexe.Text

        ' --- Confirmation ---
        Dim result As DialogResult = MessageBox.Show("Souhaitez-vous vraiment modifier cet enregistrement ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Dim row As DataGridViewRow = dgvEtudiants.CurrentRow
            row.Cells(0).Value = Nam
            row.Cells(1).Value = Clas
            row.Cells(2).Value = Sector
            row.Cells(3).Value = Ag
            row.Cells(4).Value = Sex

            MessageBox.Show("✏️ Les informations ont été modifiées avec succès.", "Modification réussie", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        ' --- Vérifier qu'une ligne est sélectionnée ---
        If dgvEtudiants.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner une ligne à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' --- Confirmation ---
        Dim result As DialogResult = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet enregistrement ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.Yes Then
            dgvEtudiants.Rows.Remove(dgvEtudiants.CurrentRow)
            MessageBox.Show("🗑️ L'enregistrement a été supprimé avec succès.", "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub dgvEtudiants_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEtudiants.CellContentClick

    End Sub
End Class
