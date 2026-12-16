using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.ViewModels
{
    /// <summary>
    /// Представляет элемент списка, который пользователь может выбрать
    /// </summary>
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

        /// <summary>
        /// Представляет элемент списка, который пользователь может выбрать
        /// </summary>
        public SelectableItemViewModel(T item, string name, bool isSelected = false)
        {
            Item = item;
            Name = name;
            _isSelected = isSelected;
        }
    }
}
