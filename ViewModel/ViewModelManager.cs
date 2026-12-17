using Model.Interfaces;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public sealed class ViewModelManager
    {
        private readonly ILogic logic;
        public event Action<ViewModel> ViewModelReady;
        public event Action<ViewModel> ViewModelCloseRequested;
        public event Func<string, bool> ConfirmationRequested;
        public event Action<string> GameFinished;

        public ViewModelManager(ILogic logic) { this.logic = logic; }

        public void Start()
        {
            var viewModel = new MainViewModel(logic);
            viewModel.ShopRequested += OpenShop;
            viewModel.ConfirmRequested += Confirm;
            viewModel.GameFinished += message => GameFinished?.Invoke(message);
            Initialize(viewModel);
        }
        private bool Confirm(string message) => ConfirmationRequested?.Invoke(message) == true;
        private void OpenShop()
        {
            var viewModel = new ShopViewModel(logic);
            viewModel.EditRequested += OpenEdit;
            viewModel.ConfirmRequested += Confirm;
            Initialize(viewModel);
        }
        private void OpenEdit(ShopUnitDto unit)
        {
            if (unit != null) 
            {
                Initialize(new EditViewModel(logic, unit));
            }
        }
        private void Initialize(ViewModel viewModel)
        {
            viewModel.CloseRequested += () => ViewModelCloseRequested?.Invoke(viewModel);
            try 
            { 
                viewModel.Initialize(ready => ViewModelReady?.Invoke(ready)); 
            }
            catch 
            { 
                viewModel.Dispose(); throw; 
            }
        }
    }
}
