using MobileSalonOptimizer.Models;
using System.Collections.ObjectModel;

namespace MobileSalonOptimizer.Services
{
    public class QueueService
    {
        private readonly ObservableCollection<Client> _clientQueue = new();
        private readonly List<Operator> _operators = new();
        private int _nextClientId = 1;

        public ObservableCollection<Client> ClientQueue => _clientQueue;
        public List<Operator> Operators => _operators;

        public event Action? QueueChanged;
        public event Action? StatisticsChanged;

        public QueueService()
        {
            InitializeOperators();
        }

        private void InitializeOperators()
        {
            _operators.Add(new Operator 
            { 
                Id = "OP001", 
                Name = "Оператор 1", 
                IsAvailable = true,
                Specializations = new List<ServiceType> { ServiceType.Connection, ServiceType.SIMCardReplacement, ServiceType.TariffChange }
            });
            _operators.Add(new Operator 
            { 
                Id = "OP002", 
                Name = "Оператор 2", 
                IsAvailable = true,
                Specializations = new List<ServiceType> { ServiceType.Consultation, ServiceType.DeviceSetup, ServiceType.Other }
            });
            _operators.Add(new Operator 
            { 
                Id = "OP003", 
                Name = "Оператор 3 (Ремонт)", 
                IsAvailable = true,
                Specializations = new List<ServiceType> { ServiceType.Repair, ServiceType.DeviceSetup }
            });
        }

        public Client AddClientToQueue(Client client)
        {
            client.Id = _nextClientId++;
            client.ArrivalTime = DateTime.Now;
            
            // Автоматическое определение приоритета для VIP клиентов
            if (client.Name.Contains("VIP", StringComparison.OrdinalIgnoreCase))
            {
                client.Priority = PriorityLevel.VIP;
            }

            _clientQueue.Add(client);
            OptimizeQueue();
            QueueChanged?.Invoke();
            StatisticsChanged?.Invoke();

            return client;
        }

        public void RemoveClientFromQueue(int clientId)
        {
            var client = _clientQueue.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                _clientQueue.Remove(client);
                
                // Освобождаем оператора если клиент обслуживался
                if (!string.IsNullOrEmpty(client.AssignedOperator))
                {
                    var operatorItem = _operators.FirstOrDefault(o => o.Id == client.AssignedOperator);
                    if (operatorItem != null)
                    {
                        operatorItem.IsAvailable = true;
                        operatorItem.CurrentClientId = 0;
                    }
                }
                
                QueueChanged?.Invoke();
                StatisticsChanged?.Invoke();
                OptimizeQueue();
            }
        }

        public void MarkClientAsServed(int clientId)
        {
            var client = _clientQueue.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                client.IsServed = true;
                client.ServiceEndTime = DateTime.Now;
                
                if (!string.IsNullOrEmpty(client.AssignedOperator))
                {
                    var operatorItem = _operators.FirstOrDefault(o => o.Id == client.AssignedOperator);
                    if (operatorItem != null)
                    {
                        operatorItem.IsAvailable = true;
                        operatorItem.CurrentClientId = 0;
                        operatorItem.TotalClientsServed++;
                        
                        // Обновляем среднее время обслуживания
                        operatorItem.AverageServiceTimeMinutes = 
                            (operatorItem.AverageServiceTimeMinutes * (operatorItem.TotalClientsServed - 1) + 
                             (client.ServiceEndTime.Value - client.ServiceStartTime.Value).TotalMinutes) 
                            / operatorItem.TotalClientsServed;
                    }
                }
                
                QueueChanged?.Invoke();
                StatisticsChanged?.Invoke();
            }
        }

        public void StartServingClient(int clientId, string operatorId)
        {
            var client = _clientQueue.FirstOrDefault(c => c.Id == clientId);
            var operatorItem = _operators.FirstOrDefault(o => o.Id == operatorId);
            
            if (client != null && operatorItem != null)
            {
                client.AssignedOperator = operatorId;
                client.ServiceStartTime = DateTime.Now;
                operatorItem.IsAvailable = false;
                operatorItem.CurrentClientId = clientId;
                
                QueueChanged?.Invoke();
                StatisticsChanged?.Invoke();
            }
        }

        public void OptimizeQueue()
        {
            // Сортировка очереди по приоритету и времени прибытия
            var sortedQueue = _clientQueue
                .Where(c => !c.IsServed && string.IsNullOrEmpty(c.AssignedOperator))
                .OrderByDescending(c => GetPriorityValue(c.Priority))
                .ThenBy(c => c.ArrivalTime)
                .ToList();

            // Перераспределение клиентов между свободными операторами
            foreach (var client in sortedQueue)
            {
                var suitableOperator = FindBestOperatorForClient(client);
                if (suitableOperator != null)
                {
                    StartServingClient(client.Id, suitableOperator.Id);
                }
            }
        }

        private int GetPriorityValue(PriorityLevel priority)
        {
            return priority switch
            {
                PriorityLevel.VIP => 4,
                PriorityLevel.High => 3,
                PriorityLevel.Normal => 2,
                PriorityLevel.Low => 1,
                _ => 0
            };
        }

        private Operator? FindBestOperatorForClient(Client client)
        {
            // Поиск свободного оператора с подходящей специализацией
            var suitableOperators = _operators
                .Where(o => o.IsAvailable && o.Specializations.Contains(client.RequestedService))
                .ToList();

            if (suitableOperators.Any())
            {
                // Выбираем оператора с наименьшим средним временем обслуживания
                return suitableOperators
                    .OrderBy(o => o.AverageServiceTimeMinutes)
                    .FirstOrDefault();
            }

            // Если нет оператора со специализацией, выбираем любого свободного
            return _operators.FirstOrDefault(o => o.IsAvailable);
        }

        public QueueStatistics GetStatistics()
        {
            var waitingClients = _clientQueue.Where(c => !c.IsServed && string.IsNullOrEmpty(c.AssignedOperator)).ToList();
            var servedToday = _clientQueue.Where(c => c.IsServed && c.ServiceEndTime.HasValue).ToList();
            
            var avgWaitTime = 0;
            if (servedToday.Any(c => c.ServiceStartTime.HasValue))
            {
                avgWaitTime = (int)servedToday
                    .Where(c => c.ServiceStartTime.HasValue)
                    .Average(c => (c.ServiceStartTime.Value - c.ArrivalTime).TotalMinutes);
            }

            var avgServiceDuration = 0.0;
            if (servedToday.Any(c => c.ServiceStartTime.HasValue && c.ServiceEndTime.HasValue))
            {
                avgServiceDuration = servedToday
                    .Where(c => c.ServiceStartTime.HasValue && c.ServiceEndTime.HasValue)
                    .Average(c => (c.ServiceEndTime.Value - c.ServiceStartTime.Value).TotalMinutes);
            }

            return new QueueStatistics
            {
                TotalClientsInQueue = waitingClients.Count,
                AverageWaitTimeMinutes = avgWaitTime,
                ClientsServedToday = servedToday.Count,
                AverageServiceDurationMinutes = avgServiceDuration,
                OperatorsBusy = _operators.Count(o => !o.IsAvailable),
                OperatorsAvailable = _operators.Count(o => o.IsAvailable),
                LastUpdated = DateTime.Now
            };
        }

        public List<string> GetOptimizationRecommendations()
        {
            var recommendations = new List<string>();
            var stats = GetStatistics();

            if (stats.TotalClientsInQueue > 5)
            {
                recommendations.Add("⚠️ Большая очередь! Рекомендуется открыть дополнительную стойку.");
            }

            if (stats.AverageWaitTimeMinutes > 15)
            {
                recommendations.Add($"⏱️ Среднее время ожидания ({stats.AverageWaitTimeMinutes} мин) превышает норму. Рассмотрите возможность оптимизации процессов.");
            }

            if (stats.OperatorsAvailable == 0 && stats.TotalClientsInQueue > 0)
            {
                recommendations.Add("🔴 Все операторы заняты. Клиенты ожидают в очереди.");
            }

            var vipInQueue = _clientQueue.Count(c => c.Priority == PriorityLevel.VIP && !c.IsServed);
            if (vipInQueue > 0)
            {
                recommendations.Add($"⭐ В очереди {vipInQueue} VIP-клиент(ов). Приоритетное обслуживание!");
            }

            if (!recommendations.Any())
            {
                recommendations.Add("✅ Работа салона в оптимальном режиме.");
            }

            return recommendations;
        }
    }
}
