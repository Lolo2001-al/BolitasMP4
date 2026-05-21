public class AzarRandom : IAzar
{
    private Random random = new Random();

    public int Proximo(int max)
    {
        return random.Next(max);
    }
}