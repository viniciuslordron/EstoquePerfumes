using EstoquePerfumes.Data;
using EstoquePerfumes.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace EstoquePerfumes
{
    public partial class ListarPerfumesWindow : Window
    {
        public ListarPerfumesWindow()
        {
            InitializeComponent();
            CarregarPerfumes();
        }

        private void CarregarPerfumes()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    List<Perfume> perfumes = db.Perfumes.ToList();
                    dgPerfumes.ItemsSource = perfumes;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erro ao carregar perfumes: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            CarregarPerfumes();
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
