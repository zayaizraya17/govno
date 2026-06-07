namespace MobileSalonOptimizer.Models
{
    public enum ServiceType
    {
        Connection,
        Consultation,
        Repair,
        SIMCardReplacement,
        TariffChange,
        DeviceSetup,
        Other
    }

    public enum PriorityLevel
    {
        Low,
        Normal,
        High,
        VIP
    }

    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime ArrivalTime { get; set; }
        public ServiceType RequestedService { get; set; }
        public PriorityLevel Priority { get; set; } = PriorityLevel.Normal;
        public int EstimatedDurationMinutes { get; set; }
        public string AssignedOperator { get; set; } = string.Empty;
        public bool IsServed { get; set; } = false;
        public DateTime? ServiceStartTime { get; set; }
        public DateTime? ServiceEndTime { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class Operator
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public int CurrentClientId { get; set; }
        public List<ServiceType> Specializations { get; set; } = new();
        public int TotalClientsServed { get; set; }
        public double AverageServiceTimeMinutes { get; set; }
    }

    public class QueueStatistics
    {
        public int TotalClientsInQueue { get; set; }
        public int AverageWaitTimeMinutes { get; set; }
        public int ClientsServedToday { get; set; }
        public double AverageServiceDurationMinutes { get; set; }
        public int OperatorsBusy { get; set; }
        public int OperatorsAvailable { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
