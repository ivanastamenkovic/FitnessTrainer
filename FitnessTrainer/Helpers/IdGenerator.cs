namespace FitnessTrainer.Helpers
{
    public static class IdGenerator
    {
        public static int GenerateId<T>(IEnumerable<T> items, Func<T, int> idSelector)
        {
            return items.Any() ? items.Max(idSelector) + 1 : 1;
        }
    }
}
