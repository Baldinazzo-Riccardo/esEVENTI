internal class Program
{
    static int allarmiTemperatura = 0;
    static int allarmiGas = 0;

    private static void Main(string[] args)
    {
        Sensore temperatura = new Sensore("Temperatura", 70.0);
        Sensore gas = new Sensore("Gas tossici (ppm)", 120.0);

        temperatura.Allarme += AllarmeTemperatura;
        gas.Allarme += AllarmeGas;

        Console.WriteLine("Monitoraggio Impianto Avviato");

        // Simulazione continua
        for (int i = 0; i < 20; i++)
        {
            temperatura.LeggiValore();
            gas.LeggiValore();

            Console.WriteLine("------------------------");
        }

        // Report finale
        Console.WriteLine("\nREPORT FINALE");
        Console.WriteLine($"Allarmi Temp: {allarmiTemperatura}");
        Console.WriteLine($"Allarmi Gas: {allarmiGas}");
    }

    public class SensoreEventArgs : EventArgs
    {
        public double Valore { get; }

        public SensoreEventArgs(double valore)
        {
            Valore = valore;
        }
    }

    public class Sensore
    {
        public string Nome { get; }
        public double Valore { get; }
        public double Soglia { get; }
        private Random rnd = new Random();

        // Evento
        public event EventHandler<SensoreEventArgs> Allarme;

        public Sensore(string nome, double soglia)
        {
            Nome = nome;
            Soglia = soglia;
        }

        
        public void LeggiValore()
        {
            double valore = rnd.NextDouble() * (Soglia + 50); 

            Console.WriteLine($"{Nome} = {valore:F2}");

            if (valore > Soglia)
            {
                OnAllarme(new SensoreEventArgs(valore));
            }
        }

        protected virtual void OnAllarme(SensoreEventArgs eventargs)
        {
            Allarme?.Invoke(this, eventargs);
        }
    }

    static void AllarmeGas(object sender, SensoreEventArgs eventargs)
    {
        allarmiGas++;
        Console.WriteLine($"[ALLARME GAS TOSSICI] Valore = {eventargs.Valore:F2} ppm (soglia superata!)");
    }

    static void AllarmeTemperatura(object sender, SensoreEventArgs eventargs)
    {
        allarmiTemperatura++;
        Console.WriteLine($"[ALLARME TEMPERATURA] Valore = {eventargs.Valore:F2} °C (soglia superata!)");
    }
}