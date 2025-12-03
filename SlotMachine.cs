using OpenTK.Mathematics;

namespace SlotMachine2
{
    /// <summary>
    /// Clasă care gestionează logica mașinii de sloturi
    /// </summary>
    public class SlotMachine
    {
        private Random random;
        private int[] currentSymbols; // Simbolurile curente pentru fiecare slot (0-3)
        private bool isSpinning;
        private int cyclesRemaining;
        private int totalCycles;
        private double lastCycleTime;
        private const double CycleDuration = 0.5; // 0.5 secunde per ciclu

        public int[] CurrentSymbols => currentSymbols;
        public bool IsSpinning => isSpinning;
        public int CyclesRemaining => cyclesRemaining;
        public string ResultMessage { get; private set; }

        public SlotMachine()
        {
            random = new Random();
            currentSymbols = new int[3] { 0, 0, 0 };
            isSpinning = false;
            cyclesRemaining = 0;
            totalCycles = 0;
            lastCycleTime = 0;
            ResultMessage = "";
        }

        /// <summary>
        /// Începe tragerea sloturilor
        /// </summary>
        /// <param name="cycles">Numărul de cicluri de rotire</param>
        public void StartSpin(int cycles)
        {
            if (isSpinning) return;

            isSpinning = true;
            cyclesRemaining = cycles;
            totalCycles = cycles;
            lastCycleTime = 0;
            ResultMessage = "";

            // Inițializează cu simboluri random
            for (int i = 0; i < 3; i++)
            {
                currentSymbols[i] = random.Next(0, 4);
            }
        }

        /// <summary>
        /// Actualizează starea mașinii (apelat în fiecare frame)
        /// </summary>
        /// <param name="deltaTime">Timpul trecut de la ultimul frame (în secunde)</param>
        public void Update(double deltaTime)
        {
            if (!isSpinning) return;

            lastCycleTime += deltaTime;

            // Dacă a trecut timpul pentru un ciclu, schimbă simbolurile
            if (lastCycleTime >= CycleDuration)
            {
                lastCycleTime = 0;
                cyclesRemaining--;

                // Schimbă toate simbolurile aleatoriu
                for (int i = 0; i < 3; i++)
                {
                    currentSymbols[i] = random.Next(0, 4);
                }

                // Dacă s-au terminat ciclurile, oprește și verifică rezultatul
                if (cyclesRemaining <= 0)
                {
                    isSpinning = false;
                    CheckResult();
                }
            }
        }

        /// <summary>
        /// Verifică dacă jucătorul a câștigat (toate sloturile au același simbol)
        /// </summary>
        private void CheckResult()
        {
            if (currentSymbols[0] == currentSymbols[1] && currentSymbols[1] == currentSymbols[2])
            {
                ResultMessage = "CÂȘTIGAT!";
            }
            else
            {
                ResultMessage = "PIERDUT!";
            }
        }

        /// <summary>
        /// Resetează mașina
        /// </summary>
        public void Reset()
        {
            isSpinning = false;
            cyclesRemaining = 0;
            ResultMessage = "";
            for (int i = 0; i < 3; i++)
            {
                currentSymbols[i] = 0;
            }
        }
    }
}

