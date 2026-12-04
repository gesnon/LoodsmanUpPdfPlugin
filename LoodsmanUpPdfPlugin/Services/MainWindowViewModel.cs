using Ascon.Plm.Loodsman.PluginSDK;
using LoodsmanUpPdfPlugin.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin.Services
{
    public class MainWindowViewModel
    {
        private readonly IReadOnlyList<string> _selectedObjectIds;
        public ObservableCollection<LoodsmanObject> _selectedLoodsmanObjects { get; private set; }

        private readonly LoodsmanService _loodsmanService;
        private bool _isBusy;
        public MainWindowViewModel(
            INetPluginCall client,
            IReadOnlyList<string> selectedObjectIds)
        {
            _selectedObjectIds = selectedObjectIds;
            _loodsmanService = new LoodsmanService(client);
            _selectedLoodsmanObjects = new ObservableCollection<LoodsmanObject>();
            SetSelectedLoodsmanObject();

        }

        public MainWindowViewModel()
        {

        }
        public bool IsBusy
        {
            get { return _isBusy; }
            private set { _isBusy = value; OnPropertyChanged(); }
        }


        public List<LoodsmanObject> GetSelectedLoodsmanObject()
        {
            List<LoodsmanObject> result = new List<LoodsmanObject>();

            foreach (string id in _selectedObjectIds)
            {
                LoodsmanObject selectedObject = _loodsmanService.GetInfoAboutVersion(int.Parse(id), 15);
                if (selectedObject != null)
                {
                    result.Add(selectedObject);
                    _selectedLoodsmanObjects.Add(selectedObject);
                }

            }


            return result;
        }

        public void SetSelectedLoodsmanObject()
        {
            List<LoodsmanObject> result = new List<LoodsmanObject>();

            foreach (string id in _selectedObjectIds)
            {
                LoodsmanObject selectedObject = _loodsmanService.GetInfoAboutVersion(int.Parse(id), 15);
                if (selectedObject != null)
                {
                    _selectedLoodsmanObjects.Add(selectedObject);
                }

            }

        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
