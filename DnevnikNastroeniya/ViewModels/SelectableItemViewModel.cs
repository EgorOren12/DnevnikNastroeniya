using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.ViewModels
{
    public class SelectableItemViewModel<T> : ViewModelBase
    {
        private bool _isSelected;

        public T Item { get; }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public string Name { get; }

        public SelectableItemViewModel(T item, string name, bool isSelected = false)
        {
            Item = item;
            Name = name;
            _isSelected = isSelected;
        }
    }
}
