using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileSalonOptimizer.Models;
using MobileSalonOptimizer.Services;
using System.Collections.ObjectModel;

namespace MobileSalonOptimizer.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly QueueService _queueService;

        [ObservableProperty]
        private ObservableCollection<Client> _clientQueue = new();

        [ObservableProperty]
        private ObservableCollection<Operator> _operators = new();

        [ObservableProperty]
        private QueueStatistics _statistics = new();

        [ObservableProperty]
        private ObservableCollection<string> _recommendations = new();

        [ObservableProperty]
        private string _newClientName = string.Empty;

        [ObservableProperty]
        private string _newClientPhone = string.Empty;

        [ObservableProperty]
        private ServiceType _selectedServiceType = ServiceType.Connection;

        [ObservableProperty]
        private PriorityLevel _selectedPriority = PriorityLevel.Normal;

        [ObservableProperty]
        private int _estimatedDuration = 10;

        [ObservableProperty]
        private Client? _selectedClient;

        public MainViewModel()
        {
            _queueService = new QueueService();
            _queueService.QueueChanged += OnQueueChanged;
            _queueService.StatisticsChanged += OnStatisticsChanged;
            
            RefreshData();
            UpdateRecommendations();
        }

        private void OnQueueChanged()
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                RefreshData();
            });
        }

        private void OnStatisticsChanged()
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                UpdateStatistics();
                UpdateRecommendations();
            });
        }

        private void RefreshData()
        {
            ClientQueue.Clear();
            foreach (var client in _queueService.ClientQueue)
            {
                ClientQueue.Add(client);
            }

            Operators.Clear();
            foreach (var operatorItem in _queueService.Operators)
            {
                Operators.Add(operatorItem);
            }
        }

        private void UpdateStatistics()
        {
            Statistics = _queueService.GetStatistics();
        }

        private void UpdateRecommendations()
        {
            Recommendations.Clear();
            foreach (var recommendation in _queueService.GetOptimizationRecommendations())
            {
                Recommendations.Add(recommendation);
            }
        }

        [RelayCommand]
        private void AddClient()
        {
            if (string.IsNullOrWhiteSpace(NewClientName))
            {
                return;
            }

            var client = new Client
            {
                Name = NewClientName,
                Phone = NewClientPhone,
                RequestedService = SelectedServiceType,
                Priority = SelectedPriority,
                EstimatedDurationMinutes = EstimatedDuration
            };

            _queueService.AddClientToQueue(client);
            
            // Очистка формы
            NewClientName = string.Empty;
            NewClientPhone = string.Empty;
            EstimatedDuration = 10;
        }

        [RelayCommand]
        private void RemoveClient(object? parameter)
        {
            if (parameter is Client client)
            {
                _queueService.RemoveClientFromQueue(client.Id);
            }
        }

        [RelayCommand]
        private void MarkAsServed(object? parameter)
        {
            if (parameter is Client client)
            {
                _queueService.MarkClientAsServed(client.Id);
            }
        }

        [RelayCommand]
        private void AssignToOperator(object? parameter)
        {
            if (parameter is Client client)
            {
                var availableOperator = _queueService.Operators.FirstOrDefault(o => o.IsAvailable);
                if (availableOperator != null)
                {
                    _queueService.StartServingClient(client.Id, availableOperator.Id);
                }
            }
        }

        [RelayCommand]
        private void OptimizeQueue()
        {
            _queueService.OptimizeQueue();
        }

        [RelayCommand]
        private void RefreshStatistics()
        {
            UpdateStatistics();
            UpdateRecommendations();
        }

        // Добавление тестовых данных для демонстрации
        [RelayCommand]
        private void AddDemoClients()
        {
            var clients = new[]
            {
                new Client { Name = "Иванов Иван", Phone = "+7-900-123-45-67", RequestedService = ServiceType.Connection, Priority = PriorityLevel.Normal, EstimatedDurationMinutes = 15 },
                new Client { Name = "Петров Петр (VIP)", Phone = "+7-900-987-65-43", RequestedService = ServiceType.TariffChange, Priority = PriorityLevel.VIP, EstimatedDurationMinutes = 10 },
                new Client { Name = "Сидорова Анна", Phone = "+7-900-555-35-35", RequestedService = ServiceType.Repair, Priority = PriorityLevel.High, EstimatedDurationMinutes = 30 },
                new Client { Name = "Козлов Дмитрий", Phone = "+7-900-111-22-33", RequestedService = ServiceType.Consultation, Priority = PriorityLevel.Low, EstimatedDurationMinutes = 20 },
                new Client { Name = "Новикова Елена", Phone = "+7-900-444-55-66", RequestedService = ServiceType.SIMCardReplacement, Priority = PriorityLevel.Normal, EstimatedDurationMinutes = 5 }
            };

            foreach (var client in clients)
            {
                _queueService.AddClientToQueue(client);
            }
        }
    }
}
