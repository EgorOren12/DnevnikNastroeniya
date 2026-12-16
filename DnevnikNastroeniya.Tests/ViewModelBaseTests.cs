using DnevnikNastroeniya.ViewModels;
using Xunit;
namespace DnevnikNastroeniya.Tests;
/// <summary>
/// Описывает view model base tests в приложении
/// </summary>
public sealed class ViewModelBaseTests
{
 /// <summary>
 /// Описывает sample view model в приложении
 /// </summary>
 private sealed class SampleViewModel : ViewModelBase { private string _value = "initial"; public string Value { get => _value; set => SetProperty(ref _value, value); } }
 /// <summary>
 /// Выполняет операцию: set property  changed value  raises property changed
 /// </summary>
 [Fact] public void SetProperty_ChangedValue_RaisesPropertyChanged() { var vm = new SampleViewModel(); string? name = null; vm.PropertyChanged += (_, e) => name = e.PropertyName; vm.Value = "updated"; Assert.Equal(nameof(SampleViewModel.Value), name); }
 /// <summary>
 /// Выполняет операцию: set property  same value  does not raise property changed
 /// </summary>
 [Fact] public void SetProperty_SameValue_DoesNotRaisePropertyChanged() { var vm = new SampleViewModel { Value = "same" }; var count = 0; vm.PropertyChanged += (_, _) => count++; vm.Value = "same"; Assert.Equal(0, count); }
}
