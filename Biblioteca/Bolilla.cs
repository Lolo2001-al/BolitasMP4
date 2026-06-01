namespace BolilleroSim
{
    public class Bolilla : ICloneable
    {
        public int Numero { get; set; }

        public Bolilla(int numero)
        {
            Numero = numero;
        }

        public object Clone()
        {
            return new Bolilla(this.Numero);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Bolilla otra)
                return this.Numero == otra.Numero;
            return false;
        }

        public override int GetHashCode()
        {
            return Numero.GetHashCode();
        }
    }
}