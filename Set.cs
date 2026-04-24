namespace TrainingSesionApp
{
    internal class Set
    {
        public int nSet { get; set; }
        public int reps { get; set; }

        // Añade esto
        public string FullDescription => $"Set {nSet} - {reps} reps";

        public Set(int reps, int nSet)
        {
            this.reps = reps;
            this.nSet = nSet;
        }
    }
}