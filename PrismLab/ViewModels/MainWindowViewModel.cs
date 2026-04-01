using Prism.Events;
using Prism.Mvvm;
using System;
using System.Net.Http;
using System.Net.Security;
using System.Windows;

namespace PrismLab.ViewModels
{
    class ItemAddedEvent : PubSubEvent<int> { }

    class PowerEvent : PubSubEvent<object[]>
    {

    }

    public class TickerSymbolSelectedEvent : PubSubEvent<string> { }


    public class MainWindowViewModel : BindableBase
    {
        private string _title = "Prism Application";
        private readonly IEventAggregator _ea;

        TickerSymbolSelectedEvent _event;

        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }


        public MainWindowViewModel(IEventAggregator eventAggregator)
        {
            this._ea = eventAggregator;

            //_ea.GetEvent<PowerEvent>().Subscribe((args) =>
            //{
            //    MessageBox.Show(args.GetType().Name);
            //});

            //var s = _ea.GetEvent<PowerEvent>();
            //s.Publish(new object[] { 1, 2, 3 });

          

            //HttpClient hc = new HttpClient();

            //hc.GetStringAsync("www.google.com");

            //_ea.GetEvent<ItemAddedEvent>().Subscribe(item => { /* do sth*/ }, threadOption: ThreadOption.UIThread);

            //this._ea.GetEvent<ItemAddedEvent>().Subscribe(filter: (a) =>
            //{
            //   return  true;
            //});
        }
    }
}
