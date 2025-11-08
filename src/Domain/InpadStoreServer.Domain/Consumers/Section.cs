using InpadStoreServer.Domain.Common;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.Domain.Extensions;

namespace InpadStoreServer.Domain;

public class Section : BaseEntity
{
    /// <summary>
    /// Название секции
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Суммарная мощность по вводам
    /// </summary>
    public double PowerLimit { get; set; }
    
    /// <summary>
    /// Кол-во этажей
    /// </summary>
    public int Floors { get; set; }
    
    public int SubjectId { get; set; }
    public virtual Subject Subject { get; set; }

    public virtual ICollection<Consumer> Consumers { get; set; } = new List<Consumer>();

    public List<Input> Inputs { get; set; } = [];
    
    public List<Input> EmergencyInputs { get; set; } = [];
    
    private bool HasLimit => PowerLimit > 0;

    private double InputLimit => PowerLimit / 2;

    private int OnePpuCategoryCount => Consumers.Count(x => x.ConsumerCategory is ConsumerCategory.OnePpu);
    
    private int OneCategoryCount => Consumers.Count(x => x.ConsumerCategory is ConsumerCategory.One);
    
    private const int DefaultInputCount = 2;

    public void Add(Consumer consumer)
    {
        Consumers.Add(consumer);
        Update(consumer);
    }

    public void Update(Consumer consumer)
    {
        ChangeSectionIfNeeded(consumer);
        consumer.CalculateFactors(this);
        CalculateMaxMismatchFactor(Consumers.ToList(), consumer);
    }

    private void ChangeSectionIfNeeded(Consumer consumer)
    {
        if (Consumers.Contains(consumer) is false)
        {
            consumer.SectionId = Id;
        }
    }
    
    private void CalculateMaxMismatchFactor(List<Consumer> consumers, Consumer consumer)
    {
        var maxConsumer = consumers.MaxBy(x => x.InstalledCapacity);

        if (maxConsumer is null || maxConsumer.InstalledCapacity > consumer.InstalledCapacity)
            consumer.MaxMismatchFactor = 0.9;
        else
            consumer.MaxMismatchFactor = 1;
        consumer.CalculateAdditionalPowerFactors();
    }

    /// <summary>
    /// Группируем и распределяем потребители по вводам.
    /// </summary>
    public void GroupByInputs()
    {
        //TODO: подумать на greedy алгоритмом
        var consumers = Consumers
            .OrderByDescending(x => x.InstalledCapacity)
            .ToList();

        if (HasLimit is false)
        {
            DistributeForUnlimited(consumers);
            return;
        }
        
        var inputCount = GetInputCount(consumers);
        TryDistribute(consumers, inputCount);
    }

    /// <summary>
    /// Без ограниченное распределение потребителей. По дефолту всегда 2 ввода. 
    /// </summary>
    private void DistributeForUnlimited(List<Consumer> consumers)
    { 
        DistributeByInputs(consumers, DefaultInputCount);
        Calculate(Inputs);
    }

    /// <summary>
    /// Рассчитываем кол-во вводов по списку потребителей. Гарантируем что кол-во ВСЕГДА ЧЕТНО
    /// </summary>
    private int GetInputCount(List<Consumer> consumers)
    {
        var totalRatedPower = consumers.Sum(x => x.RatedPower);

        if (PowerLimit >= totalRatedPower)
            return DefaultInputCount;
        
        var approximateQty = (int)Math.Ceiling(totalRatedPower / PowerLimit);
        return approximateQty * 2;
    }

    private void TryDistribute(List<Consumer> consumers, int inputCount)
    {
        DistributeByInputs(consumers, inputCount);
        Calculate(Inputs);
        
        if (IsValidDistribution())
            return;
        
        var remains = Inputs.Select(x => InputLimit - x.TotalRatedPower).ToList();
        if (remains.Sum() < 0)
        {
            DistributeByInputs(consumers, inputCount + 2);
            Calculate(Inputs);   
        }
    }

    /// <summary>
    /// Распределение потребителей по вводам. Группируем сначала по типу Elevator, затем по Other и в конце по Consumer.
    /// Потребители типа Consumer распределяем последними, т.к они позволяют более равномерно разбить потребители по вводом,
    /// чтоб не было больших перекосов по суммарным мощностям вводов
    /// </summary>
    private void DistributeByInputs(List<Consumer> consumers, int inputCount)
    {
        InitializeInputs(inputCount);

        var groupedConsumers = consumers.GroupBy(x => x.ConsumerType).ToList();
        
        DistributeElevators(groupedConsumers.FirstOrDefault(x => x.Key is ConsumerType.Elevator));

        DistributeOtherConsumers(groupedConsumers.FirstOrDefault(x => x.Key is ConsumerType.Other));
        
        DistributeApartments(groupedConsumers.FirstOrDefault(x => x.Key is ConsumerType.Apartment));
    }
   
    private void DistributeApartments(IGrouping<ConsumerType, Consumer>? grouping)
    {
        if (grouping is null)
            return;
        
        var avgRemains = Inputs
            .Select(x => Math.Abs(InputLimit - x.TotalRatedPower))
            .ToArray();
        
        foreach (var apartment in grouping.ToList())
        {
            if (CanUniformDistribute(avgRemains))
                UniformDistribute(apartment, (int)apartment.Quantity);
            else
                BalanceDistributeV2(apartment, avgRemains.ToList());
        }
    }

    private bool CanUniformDistribute(double[] remains)
    {
        if (remains.Length % 2 != 0)
            throw new ArgumentException("The number of items must be even.");

        for (var i = 0; i < remains.Length; i+=2)
        {
            var first = remains[i];
            var second = remains[i + 1];
            
            if (MathExtensions.IsPercentageDifferenceLessOrEqual(first, second) is false)
                return false;
        }
        
        return true;
    }

    /// <summary>
    /// Here we balance the consumer of type Apartment by inputs
    /// </summary>
    private void BalanceDistribute(Consumer consumer, double[] remains)
    {
        var items = new int[remains.Length];
        var approximatePower = consumer.RatedPower / consumer.Quantity;
        var qty = (int)consumer.Quantity;

        for (var i = 0; i < remains.Length; i+=2)
        {
            if (qty <= 0)
                break;
            
            var diff = Math.Abs(remains[i] - remains[i + 1]);
            var count = (int)Math.Round(diff / approximatePower);
            
            if (remains[i] > remains[i + 1])
                items[i] = count;
            else
                items[i + 1] = count;   
            qty -= count;
        }

        for (var i = 0; i < Inputs.Count; i++)
        {
            if (items[i] > 0)
                Inputs[i].Add(consumer.Chunk(items[i]));
        }
        
        UniformDistribute(consumer, qty);
    }
    
    private void BalanceDistributeV2(Consumer consumer, List<double> remains)
    {
        var approximatePower = consumer.RatedPower / consumer.Quantity;
        var qty = (int)consumer.Quantity;
        var minIndex = remains.IndexOf(remains.Min());
        var items = new int[remains.Count];
        
        for (var i = 0; i < remains.Count; i++)
        {
            if (i == minIndex || qty <= 0)
                continue;
            
            var diff = Math.Abs(remains[i] - remains[minIndex]);
            var count = (int)Math.Round(diff / approximatePower);
            if (count > qty)
            {
                items[i] = qty;
                break;
            }
            items[i] = count;
            qty -= count;
        }

        for (var i = 0; i < Inputs.Count; i++)
        {
            if (items[i] > 0)
                Inputs[i].Add(consumer.Chunk(items[i]));
        }
        
        UniformDistribute(consumer, qty);
    }
    
    /// <summary>
    /// Равномерное распределение потребителей типа Consumer. Делим на каждый ввод поровну
    /// </summary>
    private void UniformDistribute(Consumer apartment, int qty)
    {
        var avgLen = qty / Inputs.Count;
        var reminder = qty % Inputs.Count;
        
        foreach (var input in Inputs)
        {
            var chunkSize = avgLen + (reminder > 0 ? 1 : 0);
            reminder--;
            var consumer = input.Consumers.FirstOrDefault(x => x.Uid == apartment.Uid);
            Consumer consumer1;
            if (consumer is not null)
            {
                input.Remove(consumer);
                consumer1 = apartment.Chunk(chunkSize + (int)consumer.Quantity);
                RecalculateFactors(input.Consumers, consumer1);
                input.Add(consumer1);
            }
            else
            {
                consumer1 = apartment.Chunk(chunkSize);
                RecalculateFactors(input.Consumers, consumer1);
                input.Add(consumer1);
            }
        }
    }
    
    private void RecalculateFactors(List<Consumer> consumers, Consumer consumer)
    {
        consumer.CalculateFactors(this);
        consumer.CalculateAdditionalPowerFactors();
        CalculateMaxMismatchFactor(consumers, consumer);
    }

    /// <summary>
    /// Распределение потребителей типа Elevator. Гарантируем только 1 потребитель на каждый ввод.
    /// В противном случае выкидываем исключения типа <see cref="ArgumentException"/>
    /// </summary>
    private void DistributeElevators(IGrouping<ConsumerType, Consumer>? grouping)
    {
        if (grouping is null)
            return;
        
        var elevators = grouping.ToList();
        if (elevators.Count > Inputs.Count)
            throw new ArgumentException();
        
        foreach (var elevator in elevators)
        {
            var min = GetIndexMinInput();
            Inputs[min].Consumers.Add(elevator.Clone());
        }
    }
    
    /// <summary>
    /// Распределения потребителя типа Other. Для каждого потребителя мы ищем ввод с минимальной мощностью
    /// Если расчетная мощность потребителя (всех, кроме Лифтов), превышает (InputLimit - ограничение по вводу), тогда дробим ее 'n' частей,
    /// чтобы мощность i-ой части была меньше InputLimit
    /// </summary>
    private void DistributeOtherConsumers(IGrouping<ConsumerType, Consumer>? grouping)
    {
        if (grouping is null)
            return;
        
        var otherConsumers = HasLimit
            ? SplitConsumers(grouping.ToList())
            : grouping.ToList();
        
        foreach (var consumer in otherConsumers)
        {
            var min = consumer.ConsumerCategory switch
            {
                ConsumerCategory.One when OneCategoryCount > 1 => GetIndexMinInput(x =>
                    x.Consumers.Any(c => c.ConsumerCategory is ConsumerCategory.One)),
                ConsumerCategory.OnePpu when OnePpuCategoryCount > 1 => GetIndexMinInput(x =>
                    x.Consumers.Any(c => c.ConsumerCategory is ConsumerCategory.OnePpu)),
                _ => GetIndexMinInput()
            };
            Inputs[min].Consumers.Add(consumer.Clone());
        }
    }

    private List<Consumer> SplitConsumers(List<Consumer> consumers)
    {
        var splitConsumers = new List<Consumer>();
        
        foreach (var consumer in consumers)
        {
            if (consumer.InstalledCapacity > InputLimit)
                splitConsumers.AddRange(Split(consumer));
            else
                splitConsumers.Add(consumer);
        }

        return splitConsumers;
    }

    private List<Consumer> Split(Consumer consumer)
    {
        List<Consumer> splittedConsumers = [];
        var remains = consumer.Quantity - (int)consumer.Quantity;
        var avgLen = (int)consumer.Quantity / Inputs.Count;
        var reminder = (int)consumer.Quantity % Inputs.Count;
    
        for (var i = 0; i < Inputs.Count; i++)
        {
            var chunkSize = avgLen + (reminder > 0 ? 1 + remains : 0);
            reminder--;
            splittedConsumers.Add(consumer.Chunk(chunkSize));
        }

        return splittedConsumers;
    }

    private int GetIndexMinInput(Func<Input, bool>? predicate = null)
    {
        var sortedInputs = Inputs.OrderBy(x => x.TotalInstalledCapacity).ToList();
        var input = sortedInputs
            .Where(predicate ?? (_ => true))
            .FirstOrDefault() ?? sortedInputs.First();
        return Inputs.IndexOf(input);
    }

    /// <summary>
    /// Генерируем список вводов
    /// </summary>
    private void InitializeInputs(int inputCount) =>
        Inputs = Enumerable.Range(0, inputCount).Select(x => Input.Create(x + 1)).ToList();
    
    private void Calculate(List<Input> inputs)
    {
        foreach (var input in inputs)
        {
            foreach (var consumer in input.Consumers)
            {
                consumer.CalculateFactors(this);
                CalculatePower(input, consumer);
            }
        }
    }

    private void CalculatePower(Input input, Consumer consumer)
    {
        MaxMismatchFactorCalculator.Calculate(input, consumer);
        consumer.CalculateAdditionalPowerFactors();
    }

    /// <summary>
    /// Проверка на перекос по вводам. Для пары вводов (Input1, Input2) перекос не должен быть больше 15%.
    /// Для группы по 2 (Input1 + Input2 | Input3 + Input4) не должен быть перекос больше 30%
    /// </summary>
    private bool IsValidDistribution() => IsValidDistributionBetweenInputs() && IsValidDistributionBetweenPairsInputs();

    /// <summary>
    /// Проверка для пары вводов. Пробегаемся по вводам парами и проверяем разницу
    /// </summary>
    /// <returns>False - если разница между 2 вводами больше 15% либо сумма 2 вводов больше PowerLimit, в сотальный случаях True</returns>
    private bool IsValidDistributionBetweenInputs()
    {
        for (var i = 0; i < Inputs.Count - 1; i+=2)
        {
            var first = Inputs[i].TotalRatedPower;
            var second = Inputs[i + 1].TotalRatedPower;

            if (MathExtensions.IsPercentageDifferenceLessOrEqual(first, second) is false)
                return false;

            var inputsSum = first + second;
            if (MathExtensions.IsPercentageDifferenceLessOrEqual(inputsSum, PowerLimit, percent: 5d) is false)
                return false;
        }

        return true;
    }
    
    private bool IsValidDistributionBetweenPairsInputs() => true;

    /// <summary>
    /// Расчёт аварийного режима. По сути на 1 аварийном вводу пара обычных вводов. Если потребители разбиты на разным вводам
    /// то в аварийном они суммируются
    /// </summary>
    public void GroupEmergencyInputs()
    {
        var index = 0;
        for (var i = 0; i < Inputs.Count - 1; i+=2)
        {
            var inputs = Inputs
                .Skip(i)
                .Take(i + 2)
                .ToList();
            
            var consumers = JoinAndRecalculateConsumers(inputs);
            EmergencyInputs.Add(Input.Create(i + 1, i + 2));
            EmergencyInputs[index].AddRange(consumers);
            index++;
        }
        Calculate(EmergencyInputs);
    }

    private List<Consumer> JoinAndRecalculateConsumers(List<Input> inputs)
    {
        var consumers = JoinConsumers(inputs);
        foreach (var consumer in consumers)
            RecalculateFactors(consumers, consumer);
        return consumers;
    }

    // Объедением потребители, если потребители разбились на 2, то складываем их кол-ва
    private List<Consumer> JoinConsumers(List<Input> inputs)
    {
        var consumers = inputs.SelectMany(x => x.Consumers)
            .GroupBy(c => new { c.Name, c.InstalledCapacityPerUnit })
            .Select(g => g.First().Chunk(g.Sum(x => x.Quantity)))
            .OrderByDescending(x => x.RatedPower)
            .ToList();
        
        return JoinElevators(consumers);
    }

    private List<Consumer> JoinElevators(List<Consumer> consumers)
    {
        var elevators = consumers
            .Where(x => x.ConsumerType is ConsumerType.Elevator)
            .GroupBy(c => new { c.InstalledCapacityPerUnit })
            .Select(g => g.First().Chunk(g.Sum(x => x.Quantity)))
            .ToList();

        return consumers
            .Where(x => x.ConsumerType is not ConsumerType.Elevator)
            .Concat(elevators)
            .ToList();
    } 
}