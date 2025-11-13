Public Class Form1

    '=== Event Saat Form Dimuat ===
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Txtnamasiswa.Focus()
        Dim arr(1, 2) As String
        arr(0, 0) = "NIRM"
        arr(0, 1) = "NAMA SISWA"
        arr(0, 2) = "JUMLAH"
        arr(1, 0) = "RATA-RATA"
        arr(1, 1) = "GRADE"
        arr(1, 2) = "KETERANGAN"

        ListView1.GridLines = True
        ListView1.View = View.Details

        ' Membuat kolom ListView
        For baris = 0 To 1
            For kolom = 0 To 2
                ListView1.Columns.Add(arr(baris, kolom), 100)
            Next
        Next

        Txtnirm.ReadOnly = True
        Txtnirm.Text = "2025111301"
    End Sub

    '=== Perhitungan Jumlah & Rata-rata (VBI) ===
    Private Sub VBI_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtvbi.TextChanged
        Txtjumlah.Text = Val(Txtvbi.Text) + Val(Txtdwi.Text) + Val(Txtbd.Text)
        Txtrata.Text = FormatNumber((Val(Txtjumlah.Text) / 3), 2)
    End Sub

    '=== Perhitungan Jumlah & Rata-rata (DWI) ===
    Private Sub DWI_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtdwi.TextChanged
        Txtjumlah.Text = Val(Txtvbi.Text) + Val(Txtdwi.Text) + Val(Txtbd.Text)
        Txtrata.Text = FormatNumber((Val(Txtjumlah.Text) / 3), 2)
    End Sub

    '=== Perhitungan Jumlah & Rata-rata (BD) ===
    Private Sub BD_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtbd.TextChanged
        Txtjumlah.Text = Val(Txtvbi.Text) + Val(Txtdwi.Text) + Val(Txtbd.Text)
        Txtrata.Text = FormatNumber((Val(Txtjumlah.Text) / 3), 2)
    End Sub

    '=== Menentukan Grade berdasarkan Rata-rata ===
    Private Sub RATA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtrata.TextChanged
        Dim rata As Double = Val(Txtrata.Text)
        If rata >= 90 Then
            Txtgrade.Text = "A"
        ElseIf rata >= 80 Then
            Txtgrade.Text = "B"
        ElseIf rata >= 70 Then
            Txtgrade.Text = "C"
        ElseIf rata >= 60 Then
            Txtgrade.Text = "D"
        Else
            Txtgrade.Text = "E"
        End If
    End Sub

    '=== [DARI GAMBAR 1] Menentukan Keterangan LULUS/TIDAK ===
    Private Sub Txtgrade_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtgrade.TextChanged
        If Txtgrade.Text = "A" Then
            Txtketerangan.Text = "LULUS"
        ElseIf Txtgrade.Text = "B" Then
            Txtketerangan.Text = "LULUS"
        ElseIf Txtgrade.Text = "C" Then
            Txtketerangan.Text = "LULUS"
        Else
            Txtketerangan.Text = "TIDAK LULUS"
        End If
    End Sub

    '=== [DARI GAMBAR 3] Tombol SIMPAN ===
    Private Sub SIMPAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btnsimpan.Click
        Dim arr(5) As String
        arr(0) = Txtnirm.Text
        arr(1) = Txtnamasiswa.Text
        arr(2) = Txtjumlah.Text
        arr(3) = Txtrata.Text
        arr(4) = Txtgrade.Text
        arr(5) = Txtketerangan.Text

        Dim list As New ListViewItem
        list = ListView1.Items.Add(arr(0))
        list.SubItems.Add(arr(1))
        list.SubItems.Add(arr(2))
        list.SubItems.Add(arr(3))
        list.SubItems.Add(arr(4))
        list.SubItems.Add(arr(5))

        ' Otomatis menambah nomor NIRM
        Txtnirm.Text = Val(Txtnirm.Text) + 1

        ' Memanggil prosedur Kosong
        Kosong()
    End Sub

    '=== [DARI GAMBAR 2] Tombol TUTUP ===
    Private Sub TUTUP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btntutup.Click
        End
    End Sub

    '=== [DARI GAMBAR 1] Prosedur Membersihkan Form (Sub Kosong) ===
    Sub Kosong()
        Txtnamasiswa.Clear()
        Txtvbi.Clear()
        Txtdwi.Clear()
        Txtbd.Clear()
        Txtjumlah.Clear()
        Txtgrade.Clear()
        Txtketerangan.Clear()
        Txtnamasiswa.Focus()
    End Sub

End Class