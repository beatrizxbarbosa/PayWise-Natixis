public class FraudDetectionService : IFraudDetectionService
{
    private const decimal Threshold = 10000;

    public bool IsHighAmount(decimal amount)
    {
        return amount >= Threshold;
    }
}
