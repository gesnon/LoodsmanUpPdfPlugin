using Ascon.Plm.Loodsman.PluginSDK;
using LoodsmanUpPdfPlugin.Entities;
using LoodsmanUpPdfPlugin.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LoodsmanUpPdfPlugin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _mainWindowViewModel;
        private readonly ClientTreeRefreshNotifier _treeRefresh;
        public MainWindow(INetPluginCall client, IReadOnlyList<string> selectedObjectIds)
        {
            InitializeComponent();
            _mainWindowViewModel = new MainWindowViewModel(client, selectedObjectIds);
            _treeRefresh = new ClientTreeRefreshNotifier(
                (IntPtr)client.PluginCall.ClientHandle);
            DataContext = _mainWindowViewModel;            
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            if (_mainWindowViewModel.IsBusy) return;            

            ObservableCollection<LoodsmanObject> test = _mainWindowViewModel._selectedLoodsmanObjects;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {

        }

        private void closeButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
