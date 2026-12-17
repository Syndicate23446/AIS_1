using Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;

namespace WpfApp
{
    public sealed class ViewManager
    {
        private readonly ViewModelManager manager;

        private static class ViewFactoryStorage<TViewModel> where TViewModel : ViewModel.ViewModel
        {
            public static Func<View> CreateView { get; set; }
            public static View CurrentView { get; set; }
        }

        public ViewManager(ILogic logic)
        {
            manager = new ViewModelManager(logic);
            Register<MainViewModel, MainWindow>();
            Register<ShopViewModel, ShopWindow>();
            Register<EditViewModel, EditWindow>();
            manager.ViewModelReady += OnViewModelReady;
            manager.ViewModelCloseRequested += OnCloseRequested;
            manager.ConfirmationRequested += Confirm;
            manager.GameFinished += FinishGame;
        }

        public void Register<TViewModel, TView>()
            where TViewModel : ViewModel.ViewModel where TView : View, new()
        {
            ViewFactoryStorage<TViewModel>.CreateView = () => new TView();
        }

        public void Start() => manager.Start();

        public void ShowView<TViewModel>(TViewModel vm, View owner = null)
            where TViewModel : ViewModel.ViewModel
        {
            var create = ViewFactoryStorage<TViewModel>.CreateView;
            if (create == null) throw new InvalidOperationException("View не зарегистрирована.");

            CloseView<TViewModel>();
            var view = create();
            ViewFactoryStorage<TViewModel>.CurrentView = view;
            view.SetViewModel(vm);
            view.Closed += (sender, e) =>
            {
                if (ViewFactoryStorage<TViewModel>.CurrentView == view)
                    ViewFactoryStorage<TViewModel>.CurrentView = null;
                vm.Dispose();
            };

            if (owner == null)
            {
                Application.Current.MainWindow = view;
                view.Show();
            }
            else
            {
                view.Owner = owner;
                view.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                view.Show();
            }
        }

        public void CloseView<TViewModel>() where TViewModel : ViewModel.ViewModel
        {
            ViewFactoryStorage<TViewModel>.CurrentView?.Close();
        }

        private void OnViewModelReady(ViewModel.ViewModel vm)
        {
            if (vm is MainViewModel main) ShowView(main);
            else if (vm is ShopViewModel shop) ShowView(shop, ViewFactoryStorage<MainViewModel>.CurrentView);
            else if (vm is EditViewModel edit) ShowView(edit, ViewFactoryStorage<ShopViewModel>.CurrentView);
            else throw new InvalidOperationException("Неизвестная ViewModel.");
        }

        private void OnCloseRequested(ViewModel.ViewModel vm)
        {
            if (vm is MainViewModel) CloseView<MainViewModel>();
            else if (vm is ShopViewModel) CloseView<ShopViewModel>();
            else if (vm is EditViewModel) CloseView<EditViewModel>();
        }

        private View ActiveView() => ViewFactoryStorage<EditViewModel>.CurrentView
            ?? ViewFactoryStorage<ShopViewModel>.CurrentView
            ?? ViewFactoryStorage<MainViewModel>.CurrentView;

        private bool Confirm(string message) =>
            MessageBox.Show(ActiveView(), message, "Подтверждение", MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;

        private void FinishGame(string message)
        {
            var view = ActiveView();
            if (view == null) return;
            MessageBox.Show(view, message, "Игра окончена", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseView<EditViewModel>();
            CloseView<ShopViewModel>();
            CloseView<MainViewModel>();
        }
    }
}
