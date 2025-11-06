using EstoquePerfumes.Data;
using EstoquePerfumes.Models;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace EstoquePerfumes
{
    public partial class CadastrarPerfumeWindow : Window
    {
        public CadastrarPerfumeWindow()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // Validações básicas
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Preencha o nome do perfume.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNome.Focus();
                return;
            }

            if (cmbGenero.SelectedItem == null)
            {
                MessageBox.Show("Selecione o gênero.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbGenero.Focus();
                return;
            }

            if (!decimal.TryParse(txtValor.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal valor))
            {
                MessageBox.Show("Valor inválido. Ex: 49.90", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtValor.Focus();
                return;
            }

            if (!int.TryParse(txtMl.Text.Trim(), out int ml))
            {
                MessageBox.Show("Volume inválido. Informe um número inteiro (ml).", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMl.Focus();
                return;
            }

            var genero = (cmbGenero.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            try
            {
                // Salva no banco
                using (var db = new AppDbContext())
                {
                    var perfume = new Perfume
                    {
                        Nome = txtNome.Text.Trim(),
                        Valor = valor,
                        Genero = genero,
                        Ml = ml
                    };

                    db.Perfumes.Add(perfume);
                    db.SaveChanges();
                }

                MessageBox.Show("Perfume cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                // Limpa campos após salvar
                txtNome.Clear();
                txtValor.Clear();
                txtMl.Clear();
                cmbGenero.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar no banco: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
