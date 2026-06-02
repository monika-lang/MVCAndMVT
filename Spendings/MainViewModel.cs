using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Spendings
{
    public ref struct TextBoxText
    {
        public ref string Text;
    }
    public class MainViewModel : INotifyPropertyChanged
    {
        private string addValueText;
        private Visibility addValueTextBoxVisibility = Visibility.Collapsed;
        private string removeValueText;
        private Visibility removeValueTextBoxVisibility = Visibility.Collapsed;
        private Visibility spendingsListVisibility = Visibility.Collapsed;
        private Visibility totalSpendingVisibility = Visibility.Collapsed;
        public string AddValueText
        {
            get => addValueText;
            set
            {
                addValueText = value;
                OnPropertyChanged(nameof(AddValueText));
            }
        }

        public Visibility AddValueTextBoxVisibility
        {
            get => addValueTextBoxVisibility;
            set
            {
                addValueTextBoxVisibility = value;
                OnPropertyChanged(nameof(AddValueTextBoxVisibility));
            }
        }

        public string RemoveValueText
        {
            get => removeValueText;
            set
            {
                removeValueText = value;
                OnPropertyChanged(nameof(RemoveValueText));
            }
        }

        public Visibility RemoveValueTextBoxVisibility
        {
            get => removeValueTextBoxVisibility;
            set
            {
                removeValueTextBoxVisibility = value;
                OnPropertyChanged(nameof(RemoveValueTextBoxVisibility));
            }
        }
        public Visibility SpendingsListVisibility
        {
            get => spendingsListVisibility;
            set
            {
                spendingsListVisibility = value;
                OnPropertyChanged(nameof(SpendingsListVisibility));
            }
        }
        public string ListText
        {
            get
            {
                StringBuilder list = new();
                foreach(var item in App.spendings)
                {
                    list.AppendLine($"ID:{item.Key}; Spending: {item.Value}$");
                }
                return list.ToString();
            }
        }
        public Visibility TotalSpendingVisibility
        {
            get => totalSpendingVisibility;
            set
            {
                totalSpendingVisibility = value;
                OnPropertyChanged(nameof(TotalSpendingVisibility));
            }
        }

        public string TotalSpending
        {
            get
            {
                int total = 0;
                foreach(var item in App.spendings)
                {
                    total += item.Value;
                }
                return $"{total}$";
            }
        }
        public ICommand ShowAddValueTextBoxCommand { get; }
        public ICommand ShowRemoveValueTextBoxCommand { get; }
        public ICommand AddValueCommand { get; }
        public ICommand RemoveValueCommand { get; }
        public ICommand ShowSpendingsListCommand { get; }
        public ICommand CloseTextCommand { get; }
        public ICommand ShowTotalSpendingCommand { get; }
        public ICommand CloseTotalSpendingCommand { get; }
        public MainViewModel()
        {
            ShowAddValueTextBoxCommand = new RelayCommand(ShowAddValueTextBox);
            ShowRemoveValueTextBoxCommand = new RelayCommand(ShowRemoveValueTextBox);
            AddValueCommand = new RelayCommand(SubmitAddValue);
            RemoveValueCommand = new RelayCommand(SubmitRemoveValue);
            ShowSpendingsListCommand = new RelayCommand(ShowSpendingsList);
            CloseTextCommand = new RelayCommand(CloseText);
            ShowTotalSpendingCommand = new RelayCommand(ShowTotalSpending);
            CloseTotalSpendingCommand = new RelayCommand(CloseTotalSpending);
        }
        private void ShowAddValueTextBox()
        {
            RemoveValueTextBoxVisibility = Visibility.Collapsed;
            SpendingsListVisibility = Visibility.Collapsed;
            TotalSpendingVisibility = Visibility.Collapsed;
            AddValueTextBoxVisibility = Visibility.Visible;
        }
        private void ShowRemoveValueTextBox()
        {
            AddValueTextBoxVisibility = Visibility.Collapsed;
            SpendingsListVisibility = Visibility.Collapsed;
            TotalSpendingVisibility = Visibility.Collapsed;
            RemoveValueTextBoxVisibility = Visibility.Visible;
        }
        private void SubmitAddValue()
        {
            App.spendings.Add(Guid.NewGuid(), Convert.ToInt32(AddValueText));

            AddValueTextBoxVisibility = Visibility.Collapsed;

            AddValueText = string.Empty;
            OnPropertyChanged(nameof(AddValueText));
            OnPropertyChanged(nameof(ListText));
        }
        private void SubmitRemoveValue()
        {
            App.spendings.Remove(Guid.Parse(RemoveValueText));

            RemoveValueTextBoxVisibility = Visibility.Collapsed;

            RemoveValueText = string.Empty;
            OnPropertyChanged(nameof(RemoveValueText));
            OnPropertyChanged(nameof(ListText));
        }
        public void ShowSpendingsList()
        {
            OnPropertyChanged(nameof(ListText));
            AddValueTextBoxVisibility = Visibility.Collapsed;
            RemoveValueTextBoxVisibility = Visibility.Collapsed;
            TotalSpendingVisibility = Visibility.Collapsed;
            SpendingsListVisibility = Visibility.Visible;
        }

        public void CloseText()
        {
            SpendingsListVisibility = Visibility.Collapsed;
        }

        public void ShowTotalSpending()
        {
            OnPropertyChanged(nameof(TotalSpending));
            AddValueTextBoxVisibility = Visibility.Collapsed;
            RemoveValueTextBoxVisibility = Visibility.Collapsed;
            SpendingsListVisibility = Visibility.Collapsed;
            TotalSpendingVisibility = Visibility.Visible;
        }
        public void CloseTotalSpending()
        {
            TotalSpendingVisibility = Visibility.Collapsed;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(name));
        }
    }
}
